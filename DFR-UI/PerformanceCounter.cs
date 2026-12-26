// MIT License
//
// Copyright(c) 2026 Matthieu Bucchianeri
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this softwareand associated documentation files(the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and /or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions :
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT.IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

using System.Collections.Generic;
using System.Diagnostics;

namespace DFR_UI
{
    // Cumulative statistics of an application, as reported by our OpenXR API layer or by SteamVR.
    struct PerformanceSnapshot
    {
        public uint ProcessId;
        public uint FramesSubmitted;
        public double CpuFrameTimeSumMs;
        public uint CpuFrameTimeSamples;
        public double GpuFrameTimeSumMs;
        public uint GpuFrameTimeSamples;
    }

    // Averages over the last few seconds.
    struct PerformanceAverages
    {
        public float? FrameRate;
        public float? CpuFrameTime; // ms
        public float? GpuFrameTime; // ms
    }

    // Derives averages from cumulative statistics sampled periodically. The averages are over a sliding window of a few
    // seconds rather than since the previous snapshot.
    class PerformanceCounter
    {
        readonly double WindowSeconds;

        struct Sample
        {
            public double Time;
            public PerformanceSnapshot Snapshot;
        }

        readonly Stopwatch Clock = Stopwatch.StartNew();
        readonly List<Sample> Samples = new List<Sample>();

        public PerformanceCounter(double windowSeconds = 3.0)
        {
            WindowSeconds = windowSeconds;
        }

        // Returns the averages over the window. Nothing is available on the first snapshot (or after a reset or a change
        // of application), and frame times are only available if frames were measured during the window.
        public PerformanceAverages Update(PerformanceSnapshot snapshot)
        {
            var now = Clock.Elapsed.TotalSeconds;
            if (Samples.Count > 0)
            {
                var newest = Samples[Samples.Count - 1].Snapshot;
                if (newest.ProcessId != snapshot.ProcessId || snapshot.FramesSubmitted < newest.FramesSubmitted)
                {
                    Samples.Clear();
                }
            }
            Samples.Add(new Sample { Time = now, Snapshot = snapshot });

            // Keep the oldest sample that still covers the whole window.
            while (Samples.Count > 2 && now - Samples[1].Time >= WindowSeconds)
            {
                Samples.RemoveAt(0);
            }

            var averages = new PerformanceAverages();
            var first = Samples[0];
            if (Samples.Count >= 2 && now > first.Time)
            {
                var oldest = first.Snapshot;
                averages.FrameRate = (float)((snapshot.FramesSubmitted - oldest.FramesSubmitted) / (now - first.Time));
                averages.CpuFrameTime = Average(snapshot.CpuFrameTimeSumMs - oldest.CpuFrameTimeSumMs,
                                                (long)snapshot.CpuFrameTimeSamples - oldest.CpuFrameTimeSamples);
                averages.GpuFrameTime = Average(snapshot.GpuFrameTimeSumMs - oldest.GpuFrameTimeSumMs,
                                                (long)snapshot.GpuFrameTimeSamples - oldest.GpuFrameTimeSamples);
            }
            return averages;
        }

        public void Reset()
        {
            Samples.Clear();
        }

        static float? Average(double sum, long samples)
        {
            if (samples <= 0 || sum <= 0)
            {
                return null;
            }
            return (float)(sum / samples);
        }
    }
}
