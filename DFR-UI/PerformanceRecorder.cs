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

using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace DFR_UI
{
    class PerformanceRecorder : IDisposable
    {
        // Averages since the previous line, rather than over a sliding window.
        readonly PerformanceCounter Performance = new PerformanceCounter(0);
        readonly Stopwatch Clock = Stopwatch.StartNew();
        readonly StreamWriter Writer;

        public readonly uint ProcessId;

        public PerformanceRecorder(string path, PerformanceSnapshot snapshot)
        {
            ProcessId = snapshot.ProcessId;
            Writer = new StreamWriter(new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read)) { AutoFlush = true };
            Writer.WriteLine("Time,Elapsed (s),FPS,GPU (ms),CPU (ms)");
            Performance.Update(snapshot);
        }

        public void Update(PerformanceSnapshot snapshot)
        {
            var averages = Performance.Update(snapshot);
            if (averages.FrameRate.HasValue)
            {
                Writer.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0:yyyy-MM-dd HH:mm:ss},{1:0.00},{2:0.00},{3:0.00},{4:0.00}",
                    DateTime.Now,
                    Clock.Elapsed.TotalSeconds,
                    averages.FrameRate,
                    averages.GpuFrameTime,
                    averages.CpuFrameTime));
            }
        }

        public void Dispose()
        {
            try
            {
                Writer.Dispose();
            }
            catch (IOException)
            {
                // Update() already reported the error.
            }
        }
    }
}
