/*
* MIT License
*
* Copyright (c) 2025 Open Media Transport Contributors
*
* Permission is hereby granted, free of charge, to any person obtaining a copy
* of this software and associated documentation files (the "Software"), to deal
* in the Software without restriction, including without limitation the rights
* to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
* copies of the Software, and to permit persons to whom the Software is
* furnished to do so, subject to the following conditions:
*
* The above copyright notice and this permission notice shall be included in all
* copies or substantial portions of the Software.
*
* THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
* IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
* FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
* AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
* LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
* OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
* SOFTWARE.
*
*/

namespace omtplayer.audio
{
    internal class ALSADevice : ALSABase
    {
        private IntPtr handle = IntPtr.Zero;
        private int configuredSampleRate = 0;
        private int configuredChannels = 0;

        public ALSADevice(string devicePath)
        {
            int hr = ALSAUnmanaged.snd_pcm_open(ref handle, devicePath, snd_pcm_stream_t.SND_PCM_STREAM_PLAYBACK, 0);
            if (hr < 0) throw new Exception("Failed to open audio device " + devicePath + ": " + hr);
        }

        public void Configure(int sampleRate, int channels)
        {
            int hr = ALSAUnmanaged.snd_pcm_set_params(
                handle,
                snd_pcm_format_t.SND_PCM_FORMAT_FLOAT_LE,
                snd_pcm_access_t.SND_PCM_ACCESS_RW_NONINTERLEAVED,
                (uint)channels,
                (uint)sampleRate,
                1,
                50000);
            if (hr < 0) throw new Exception("Failed to configure audio device: " + hr);
            configuredSampleRate = sampleRate;
            configuredChannels = channels;
        }

        public int SampleRate { get { return configuredSampleRate; } }
        public int Channels { get { return configuredChannels; } }
        internal IntPtr Handle { get { return handle; } }

        protected override void DisposeInternal()
        {
            if (handle != IntPtr.Zero)
            {
                ALSAUnmanaged.snd_pcm_close(handle);
                handle = IntPtr.Zero;
            }
            base.DisposeInternal();
        }
    }
}
