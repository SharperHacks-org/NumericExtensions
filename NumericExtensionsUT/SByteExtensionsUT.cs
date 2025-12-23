// Copyright and trademark notices at the end of this file.

using SharperHacks.CoreLibs.NumericExtensions;

using System.Diagnostics.CodeAnalysis;

namespace NumericExtensionsUT;

[ExcludeFromCodeCoverage]
[TestClass]
public class SByteExtensionsUT
{
    [TestMethod]
    public void PopCount()
    {
        var min = sbyte.MinValue;
        var max = sbyte.MaxValue;

        Console.WriteLine($"Min: {min} {min.ToBinaryString()}");
        Console.WriteLine($"Max: {max:x} {max.ToBinaryString()}");

        var zeroBits = ((sbyte)0).PopCount();
        var minBits = min.PopCount();
        var maxBits = max.PopCount();

        Assert.AreEqual(0, zeroBits);
        Assert.AreEqual(1, minBits);
        Assert.AreEqual(7, maxBits);
    }

    [TestMethod]
    public void ToBinaryString()
    {
        SByte v1 = 0x01;
        SByte v127 = 0x7F;
        SByte vMin = SByte.MinValue;
        SByte vMax = SByte.MaxValue;
        SByte vNeg1 = -1;

        var v1BStr = v1.ToBinaryString();
        var v127BStr = v127.ToBinaryString();
        var vMinBStr = vMin.ToBinaryString();
        var vMaxBStr = vMax.ToBinaryString();
        var vNeg1BStr = vNeg1.ToBinaryString();

        Console.WriteLine($"v1:   {v1BStr} ({v1})");
        Console.WriteLine($"v127: {v127BStr} ({v127})");
        Console.WriteLine($"min:  {vMinBStr} ({vMin})");
        Console.WriteLine($"max:  {vMaxBStr} ({vMax})");
        Console.WriteLine($"Neg1: {vNeg1BStr} ({vNeg1})");

        Assert.AreEqual("b00000001", v1BStr);
        Assert.AreEqual("b01111111", v127BStr);
        Assert.AreEqual("b10000000", vMinBStr);
        Assert.AreEqual("b01111111", vMaxBStr);
        Assert.AreEqual("b11111111", vNeg1BStr);
    }

    [TestMethod]
    public void ToHexString()
    {
        SByte v1 = 0x01;
        SByte v127 = 0x7F;
        SByte vMin = SByte.MinValue;
        SByte vMax = SByte.MaxValue;
        SByte vNeg1 = -1;

        var v1HexStr = v1.ToHexString();
        var v1HexStrWide = v1.ToHexString(width: 4);
        var v127HexStr = v127.ToHexString();
        var vMinHexStr = vMin.ToHexString();
        var vMaxHexStr = vMax.ToHexString();
        var vNeg1HexStr = vNeg1.ToHexString();

        Console.WriteLine(v1HexStr);
        Console.WriteLine(v1HexStrWide);
        Console.WriteLine(v127HexStr);
        Console.WriteLine(vMinHexStr);
        Console.WriteLine(vMaxHexStr);
        Console.WriteLine(vNeg1HexStr);

        Assert.AreEqual("0x01", v1HexStr);
        Assert.AreEqual("0x0001", v1HexStrWide);
        Assert.AreEqual("0x7f", v127HexStr);
        Assert.AreEqual("0x80", vMinHexStr);
        Assert.AreEqual("0x7f", vMaxHexStr);
        Assert.AreEqual("0xff", vNeg1HexStr);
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
