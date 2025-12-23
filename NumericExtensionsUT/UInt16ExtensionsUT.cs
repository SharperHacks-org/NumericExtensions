// Copyright and trademark notices at the end of this file.

using SharperHacks.CoreLibs.NumericExtensions;

using System.Diagnostics.CodeAnalysis;

namespace NumericExtensionsUT;

[ExcludeFromCodeCoverage]
[TestClass]
public class UInt16ExtensionsUT
{
    [TestMethod]
    public void MinBits()
    {
        UInt16 min = byte.MinValue;
        UInt16 max = byte.MaxValue;
        UInt16 middle = 127;

        Assert.AreEqual(1, min.MinBits());
        Assert.AreEqual(8, max.MinBits());
        Assert.AreEqual(7, middle.MinBits());
    }

    [TestMethod]
    public void PopCount()
    {
        var min = UInt16.MinValue;
        var max = UInt16.MaxValue;

        Console.WriteLine($"Min: {min}");
        Console.WriteLine($"Max: {max:x}");

        var minBits = min.PopCount();
        var maxBits = max.PopCount();

        Assert.AreEqual(0, minBits);
        Assert.AreEqual(sizeof(UInt16) * 8, maxBits);
    }

    [TestMethod]
    public void RotateLeft()
    {
        UInt16 us1 = 0x01;
        string us1Str = us1.ToBinaryString();

        var us1Rot16 = us1.RotateLeft(16);
        var us1Rot17 = us1.RotateLeft(17);

        Console.WriteLine($"RotateLeft({us1Str}, 16) == {us1Rot16.ToBinaryString()}");
        Console.WriteLine($"RotateLeft({us1Str}, 17) == {us1Rot17.ToBinaryString()}");

        Assert.AreEqual(0x01, us1Rot16);
        Assert.AreEqual(0x02, us1Rot17);
    }

    [TestMethod]
    public void RotateRight()
    {
        UInt16 us1 = 0x01;
        string us1Str = us1.ToBinaryString();

        var us1Rot16 = us1.RotateRight(16);
        var ub1Rot17 = us1.RotateRight(17);

        Console.WriteLine($"RotateRight({us1Str}, 16) == {us1Rot16.ToBinaryString()}");
        Console.WriteLine($"RotateRight({us1Str}, 17) == {ub1Rot17.ToBinaryString()}");

        Assert.AreEqual(0x01, us1Rot16);
        Assert.AreEqual(0x8000, ub1Rot17);
    }

    [TestMethod]
    public void ToBinaryString()
    {
        UInt16 v1 = 0x01;
        UInt16 v127 = 0x7F;
        UInt16 vMin = UInt16.MinValue;
        UInt16 vMax = UInt16.MaxValue;

        var v1BStr = v1.ToBinaryString();
        var v127BStr = v127.ToBinaryString();
        var vMinBStr = vMin.ToBinaryString();
        var vMaxBStr = vMax.ToBinaryString();

        Console.WriteLine($"v1:   {v1BStr} ({v1})");
        Console.WriteLine($"v127: {v127BStr} ({v127})");
        Console.WriteLine($"min:  {vMinBStr} ({vMin})");
        Console.WriteLine($"max:  {vMaxBStr} ({vMax})");

        Assert.AreEqual("b0000000000000001", v1BStr);
        Assert.AreEqual("b0000000001111111", v127BStr);
        Assert.AreEqual("b0000000000000000", vMinBStr);
        Assert.AreEqual("b1111111111111111", vMaxBStr);
    }

    [TestMethod]
    public void ToHexString()
    {
        UInt16 v1 = 0x01;
        UInt16 v127 = 0x7F;
        UInt16 vMin = UInt16.MinValue;
        UInt16 vMax = UInt16.MaxValue;

        var v1HexStr = v1.ToHexString();
        var v1HexStrWide = v1.ToHexString(width: 8);
        var v127HexStr = v127.ToHexString(width: 0);
        var vMinHexStr = vMin.ToHexString();
        var vMaxHexStr = vMax.ToHexString();

        Console.WriteLine(v1HexStr);
        Console.WriteLine(v1HexStrWide);
        Console.WriteLine(v127HexStr);
        Console.WriteLine(vMinHexStr);
        Console.WriteLine(vMaxHexStr);

        Assert.AreEqual("0x0001", v1HexStr);
        Assert.AreEqual("0x00000001", v1HexStrWide);
        Assert.AreEqual("0x7f", v127HexStr);
        Assert.AreEqual("0x0000", vMinHexStr);
        Assert.AreEqual("0xffff", vMaxHexStr);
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
