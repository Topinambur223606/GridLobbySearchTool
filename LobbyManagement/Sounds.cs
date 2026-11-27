using Microsoft.Win32;
using System;
using System.IO;
using System.Media;
using System.Threading;

namespace LobbyManagement
{
    static class Sounds
    {
        private static int lastJoinSound;
        private static readonly byte[][] origWavData;
        private static readonly Stream[] wavStreams;
        private static readonly SoundPlayer[] players;

        const int soundCount = 4;

        public static int VolumeLevel { get; private set; }
        public static bool Muted { get; private set; }

        static Sounds()
        {
            LoadSettings();
            origWavData = new byte[soundCount][];
            wavStreams = new Stream[soundCount];
            players = new SoundPlayer[soundCount];
            for (int j = 0; j < soundCount; j++)
            {
                var wavData = EmbeddedResourseManager.LoadResourceBytes($"se_lgods{j + 1}.wav");
                origWavData[j] = wavData;
                var wavDataAdjusted = AdjustVolume(wavData);
                InitPlayerFromData(j, wavDataAdjusted);
            }
        }

        private static void InitPlayerFromData(int j, byte[] bytes)
        {
            var stream = new MemoryStream(bytes);
            var player = new SoundPlayer(stream);
            player.Load();
            players[j]?.Dispose();
            wavStreams[j]?.Dispose();
            wavStreams[j] = stream;
            players[j] = player;
        }

        public static void OnJoin()
        {
            if (Muted)
            {
                return;
            }
            var count = Interlocked.Increment(ref lastJoinSound);
            players[count % 3].Play();
        }

        public static void OnLeave()
        {
            if (Muted)
            {
                return;
            }
            players[3].Play();
        }

        public static void SetMuted(bool muted)
        {
            Muted = muted;
            SaveSettings();
        }

        public static void SetVolume(int percent)
        {
            VolumeLevel = percent;
            SaveSettings();
            for (int j = 0; j < soundCount; j++)
            {
                var data = AdjustVolume(origWavData[j]);
                InitPlayerFromData(j, data);
            }
        }

        private static byte[] AdjustVolume(byte[] wav)
        {
            var volumeLevel = VolumeLevel;
            if (volumeLevel is 100)
            {
                return wav;
            }
            int pos = 12;
            while (pos + 8 <= wav.Length)
            {
                const int dataWord = 0x61746164;
                if (BitConverter.ToInt32(wav, pos) == dataWord)
                {
                    break;
                }

                int chunkSize = BitConverter.ToInt32(wav, pos + 4);
                int next = pos + 8 + chunkSize + (chunkSize & 1);
                pos = next;
            }

            int dataChunkSize = BitConverter.ToInt32(wav, pos + 4);

            byte[] result = (byte[])wav.Clone();

            int samplesStartOffset = pos + 8;

            for (int sampleOffset = 0; sampleOffset < dataChunkSize; sampleOffset += 2)
            {
                int totalOffset = samplesStartOffset + sampleOffset;
                short sample = (short)(result[totalOffset] | (result[totalOffset + 1] << 8));
                short output = (short)(sample * volumeLevel / 100);

                result[totalOffset] = (byte)output;
                result[totalOffset + 1] = (byte)(output >> 8);
            }

            return result;
        }

        private const string RegistryPath = @"HKEY_CURRENT_USER\Software\Grid2LobbySearch";
        private const string VolumeValueName = "Volume";

        public static void SaveSettings()
        {
            int value = VolumeLevel;
            if (Muted)
            {
                value |= int.MinValue;
            }
            Registry.SetValue(RegistryPath, VolumeValueName, value, RegistryValueKind.DWord);
        }

        public static void LoadSettings()
        {
            var stored = Registry.GetValue(RegistryPath, VolumeValueName, null);
            if (stored is not int value)
            {
                Muted = false;
                VolumeLevel = 100;
                return;
            }
            Muted = (value & int.MinValue) != 0;
            VolumeLevel = value & 0x7F;
        }
    }
}

