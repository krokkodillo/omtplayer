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
    internal class ALSAPresenter : ALSABase
    {
        private ALSADevice device;

        public ALSAPresenter(ALSADevice device)
        {
            this.device = device;
        }

        public void Enqueue(IntPtr data, int samplesPerChannel, int sampleRate, int channels)
        {
            IntPtr[] bufs = new IntPtr[channels];
            for (int i = 0; i < channels; i++)
            {
                bufs[i] = data + (i * samplesPerChannel * 4);
            }

            int remaining = samplesPerChannel;
            int offset = 0;

            while (remaining > 0)
            {
                IntPtr[] writeBufs = new IntPtr[channels];
                for (int i = 0; i < channels; i++)
                {
                    writeBufs[i] = bufs[i] + (offset * 4);
                }

                long written = ALSAUnmanaged.snd_pcm_writen(device.Handle, writeBufs, (IntPtr)remaining);
                if (written < 0)
                {
                    int hr = ALSAUnmanaged.snd_pcm_recover(device.Handle, (int)written, 0);
                    if (hr < 0) break;
                }
                else
                {
                    offset += (int)written;
                    remaining -= (int)written;
                }
            }
        }

        protected override void DisposeInternal()
        {
            base.DisposeInternal();
        }
    }
}
