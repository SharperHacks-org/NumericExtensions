// Copyright and trademark notices at the end of this file.

using SharperHacks.CoreLibs.NumericExtensions;

using System.Diagnostics.CodeAnalysis;

namespace NumericExtensionsUT;

[ExcludeFromCodeCoverage]
[TestClass]
public class Int64ExtensionsUT
{
    [TestMethod]
    public void PopCount()
    {
        var min = Int64.MinValue;
        var max = Int64.MaxValue;

        Console.WriteLine($"Min: {min} {min.ToBinaryString()}");
        Console.WriteLine($"Max: {max:x} {max.ToBinaryString()}");

        var zeroBits = ((Int64)0).PopCount();
        var minBits = min.PopCount();
        var maxBits = max.PopCount();

        Assert.AreEqual(0, zeroBits);
        Assert.AreEqual(1, minBits);
        Assert.AreEqual(63, maxBits);
    }

    [TestMethod]
    public void ToBinaryString()
    {
        Int64 v1 = 0x01;
        Int64 v127 = 0x7F;
        Int64 vMin = Int64.MinValue;
        Int64 vMax = Int64.MaxValue;
        Int64 vNeg1 = -1;

        var v1BStr = v1.ToBinaryString();
        var v127BStr = v127.ToBinaryString();
        var vMinBStr = vMin.ToBinaryString();
        var vMaxBStr = vMax.ToBinaryString();
        var vNeg1BStr = vNeg1.ToBinaryString();

        Console.WriteLine(v1BStr);
        Console.WriteLine(v127BStr);
        Console.WriteLine($"{vMinBStr} ({vMin})");
        Console.WriteLine($"{vMaxBStr} ({vMax})");
        Console.WriteLine($"Neg1: {vNeg1BStr} ({vNeg1})");

        Assert.AreEqual("b0000000000000000000000000000000000000000000000000000000000000001", v1BStr);
        Assert.AreEqual("b0000000000000000000000000000000000000000000000000000000001111111", v127BStr);
        Assert.AreEqual("b1000000000000000000000000000000000000000000000000000000000000000", vMinBStr);
        Assert.AreEqual("b0111111111111111111111111111111111111111111111111111111111111111", vMaxBStr);
        Assert.AreEqual("b1111111111111111111111111111111111111111111111111111111111111111", vNeg1BStr);
    }

    [TestMethod]
    public void ToHexString()
    {
        Int64 v1 = 0x01;
        Int64 v127 = 0x7F;
        Int64 vMin = Int64.MinValue;
        Int64 vMax = Int64.MaxValue;
        Int64 vNeg1 = -1;

        var v1HexStr = v1.ToHexString();
        var v1HexStrWide = v1.ToHexString(width: 32);
        var v127HexStr = v127.ToHexString(width: 0);
        var vMinHexStr = vMin.ToHexString();
        var vMaxHexStr = vMax.ToHexString();
        var vNeg1HexStr = vNeg1.ToHexString();

        Console.WriteLine(v1HexStr);
        Console.WriteLine(v1HexStrWide);
        Console.WriteLine(v127HexStr);

        Assert.AreEqual("0x0000000000000001", v1HexStr);
        Assert.AreEqual("0x00000000000000000000000000000001", v1HexStrWide);
        Assert.AreEqual("0x7f", v127HexStr);
        Assert.AreEqual("0x8000000000000000", vMinHexStr);
        Assert.AreEqual("0x7fffffffffffffff", vMaxHexStr);
        Assert.AreEqual("0xffffffffffffffff", vNeg1HexStr);
    }
}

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
