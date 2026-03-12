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

using System.Runtime.InteropServices;

namespace omtplayer.audio
{
    internal enum snd_pcm_stream_t
    {
        SND_PCM_STREAM_PLAYBACK = 0,
        SND_PCM_STREAM_CAPTURE = 1
    }

    internal enum snd_pcm_format_t
    {
        SND_PCM_FORMAT_UNKNOWN = -1,
        SND_PCM_FORMAT_S8 = 0,
        SND_PCM_FORMAT_U8 = 1,
        SND_PCM_FORMAT_S16_LE = 2,
        SND_PCM_FORMAT_S16_BE = 3,
        SND_PCM_FORMAT_U16_LE = 4,
        SND_PCM_FORMAT_U16_BE = 5,
        SND_PCM_FORMAT_S24_LE = 6,
        SND_PCM_FORMAT_S24_BE = 7,
        SND_PCM_FORMAT_U24_LE = 8,
        SND_PCM_FORMAT_U24_BE = 9,
        SND_PCM_FORMAT_S32_LE = 10,
        SND_PCM_FORMAT_S32_BE = 11,
        SND_PCM_FORMAT_U32_LE = 12,
        SND_PCM_FORMAT_U32_BE = 13,
        SND_PCM_FORMAT_FLOAT_LE = 14,
        SND_PCM_FORMAT_FLOAT_BE = 15,
        SND_PCM_FORMAT_FLOAT64_LE = 16,
        SND_PCM_FORMAT_FLOAT64_BE = 17
    }

    internal enum snd_pcm_access_t
    {
        SND_PCM_ACCESS_MMAP_INTERLEAVED = 0,
        SND_PCM_ACCESS_MMAP_NONINTERLEAVED = 1,
        SND_PCM_ACCESS_MMAP_COMPLEX = 2,
        SND_PCM_ACCESS_RW_INTERLEAVED = 3,
        SND_PCM_ACCESS_RW_NONINTERLEAVED = 4
    }

    internal class ALSAUnmanaged
    {
        private const string DLL_PATH_ALSA = "libasound.so.2";

        [DllImport(DLL_PATH_ALSA)]
        public static extern int snd_pcm_open(ref IntPtr pcm, [MarshalAs(UnmanagedType.LPStr)] string name, snd_pcm_stream_t stream, int mode);

        [DllImport(DLL_PATH_ALSA)]
        public static extern int snd_pcm_close(IntPtr pcm);

        [DllImport(DLL_PATH_ALSA)]
        public static extern int snd_pcm_set_params(IntPtr pcm, snd_pcm_format_t format, snd_pcm_access_t access, uint channels, uint rate, int soft_resample, uint latency);

        [DllImport(DLL_PATH_ALSA)]
        public static extern long snd_pcm_writen(IntPtr pcm, [MarshalAs(UnmanagedType.LPArray)] IntPtr[] bufs, IntPtr size);

        [DllImport(DLL_PATH_ALSA)]
        public static extern int snd_pcm_recover(IntPtr pcm, int err, int silent);

        [DllImport(DLL_PATH_ALSA)]
        public static extern int snd_pcm_prepare(IntPtr pcm);

        [DllImport(DLL_PATH_ALSA)]
        public static extern IntPtr snd_strerror(int errnum);
    }
}
