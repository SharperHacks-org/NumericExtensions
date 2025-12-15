// Copyright and trademark notices at the end of this file.

using SharperHacks.CoreLibs.NumericExtensions.PerfTests;
using SharperHacks.CoreLibs.PerfTests;

using System.Diagnostics;

const int iterations = 5000000 * 5;
const int calls = 2 * iterations;

// Warmup laps...
_ = UInt128.MinValue.ToBinaryStringNonGeneric();
_ = UInt128.MinValue.ToBinaryStringGeneric();
_ = UInt128.MaxValue.ToBinaryStringNonGeneric();
_ = UInt128.MaxValue.ToBinaryStringGeneric();


Stopwatch sw = new Stopwatch();

Console.WriteLine($"{calls} calls to UInt128.ToBinaryStringNonGeneric():");

sw.Start();

for(int i = 0; i < iterations; i++)
{
    _ = UInt128.MinValue.ToBinaryStringNonGeneric();
    _ = UInt128.MaxValue.ToBinaryStringNonGeneric();
}

sw.Stop();

Console.WriteLine($"Elapsed={sw.Elapsed}");
Console.WriteLine($"{(double)(sw.Elapsed.TotalMilliseconds / calls)} ms per call.\n");

Console.WriteLine($"{calls} calls to UInt128.ToBinaryStringNonGeneric():");

sw.Restart();

for (int i = 0; i < iterations; i++)
{
    _ = UInt128.MinValue.ToBinaryStringNonGeneric();
    _ = UInt128.MaxValue.ToBinaryStringNonGeneric();
}

sw.Stop();

Console.WriteLine($"Elapsed={sw.Elapsed}");
Console.WriteLine($"{(double)(sw.Elapsed.TotalMilliseconds / calls)} ms per call.\n");

Console.WriteLine($"{calls} calls to UInt128.ToBinaryStringGeneric():");

sw.Restart();

for (int i = 0; i < iterations; i++)
{
    _ = UInt128.MinValue.ToBinaryStringGeneric();
    _ = UInt128.MaxValue.ToBinaryStringGeneric();
}

sw.Stop();

Console.WriteLine($"Elapsed={sw.Elapsed}");
Console.WriteLine($"{(double)(sw.Elapsed.TotalMilliseconds / calls)} ms per call.\n");

Console.WriteLine($"{calls} calls to UInt128.ToBinaryStringGeneric():");

sw.Restart();

for (int i = 0; i < iterations; i++)
{
    _ = UInt128.MinValue.ToBinaryStringGeneric();
    _ = UInt128.MaxValue.ToBinaryStringGeneric();
}

sw.Stop();

Console.WriteLine($"Elapsed={sw.Elapsed}");
Console.WriteLine($"{(double)(sw.Elapsed.TotalMilliseconds / calls)} ms per call.\n");

/*
50000000 calls to UInt128.ToBinaryStringNonGeneric():
Elapsed=00:00:08.8033773
0.000176067546 ms per call.

50000000 calls to UInt128.ToBinaryStringNonGeneric():
Elapsed=00:00:08.1744752
0.000163489504 ms per call.

50000000 calls to UInt128.ToBinaryStringGeneric():
Elapsed=00:00:08.6399799
0.000172799598 ms per call.

50000000 calls to UInt128.ToBinaryStringGeneric():
Elapsed=00:00:08.5008129
0.00017001625800000002 ms per call.
*/

// Copyright Joseph W Donahue and Sharper Hacks LLC (US-WA)
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//   http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//
// SharperHacks is a trademark of Sharper Hacks LLC (US-Wa), and may not be
// applied to distributions of derivative works, without the express written
// permission of a registered officer of Sharper Hacks LLC (US-WA).

