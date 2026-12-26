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
using System.Net;
using System.Threading.Tasks;

namespace DFR_UI
{
    static class UpdateCheck
    {
        // Redirects to the page of the latest release, which ends with its tag (x.y or x.y.z).
        public const string LatestReleaseUrl = "https://github.com/mbucchia/PimaxMagic4All/releases/latest";

        // Returns null if there is no newer version, or if the check failed (eg: no Internet connection).
        public static Task<Version> GetNewerVersionAsync(Version current)
        {
            // HttpWebRequest can block even with its asynchronous methods (eg: to look for a proxy).
            return Task.Run(() =>
            {
                try
                {
                    var request = (HttpWebRequest)WebRequest.Create(LatestReleaseUrl);
                    request.Method = "HEAD";
                    request.AllowAutoRedirect = false;
                    request.Timeout = 10000;
                    using (var response = request.GetResponse())
                    {
                        var location = response.Headers[HttpResponseHeader.Location] ?? "";
                        var tag = location.Substring(location.LastIndexOf('/') + 1);
                        return Version.TryParse(tag, out var latest) && latest > current ? latest : null;
                    }
                }
                catch (WebException)
                {
                    return null;
                }
            });
        }
    }
}
