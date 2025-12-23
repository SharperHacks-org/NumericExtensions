// Copyright and trademark notices at the end of this file.

using SharperHacks.CoreLibs.NumericExtensions;

using System.Diagnostics.CodeAnalysis;

namespace NumericExtensionsUT;

[ExcludeFromCodeCoverage]
[TestClass]
public class ByteExtensionsUT
{
    [TestMethod]
    public void MinBits()
    {
        byte min = byte.MinValue;
        byte max = byte.MaxValue;
        byte middle = 127;

        Assert.AreEqual(1, min.MinBits());
        Assert.AreEqual(8, max.MinBits());
        Assert.AreEqual(7, middle.MinBits());
    }

    [TestMethod]
    public void PopCount()
    {
        var min = byte.MinValue;
        var max = byte.MaxValue;

        Console.WriteLine($"Min: {min}");
        Console.WriteLine($"Max: {max:x}");

        var minBits = min.PopCount();
        var maxBits = max.PopCount();

        Assert.AreEqual(0, minBits);
        Assert.AreEqual(8, maxBits);
    }

    [TestMethod]
    public void RotateLeft()
    {
        byte v1 = 0x01;
        string v1BStr = v1.ToBinaryString();

        var ub1Rot8 = v1.RotateLeft(8);
        var ub1Rot9 = v1.RotateLeft(9);

        Console.WriteLine($"RotateLeft({v1BStr}, 8) == {ub1Rot8.ToBinaryString()}");
        Console.WriteLine($"RotateLeft({v1BStr}, 9) == {ub1Rot9.ToBinaryString()}");

        Assert.AreEqual(0x01, ub1Rot8);
        Assert.AreEqual(0x02, ub1Rot9);
    }

    [TestMethod]
    public void RotateRight()
    {
        byte v1 = 0x01;
        string v1BStr = v1.ToBinaryString();

        var v1Str = v1.ToBinaryString();
        var v1Rot8 = v1.RotateRight(8);
        var v1Rot9 = v1.RotateRight(9);

        Console.WriteLine($"RotateRight({v1Str}, 8) == {v1Rot8.ToBinaryString()}");
        Console.WriteLine($"RotateRight({v1Str}, 9) == {v1Rot9.ToBinaryString()}");

        Assert.AreEqual(0x01, v1Rot8);
        Assert.AreEqual(0x80, v1Rot9);
    }

    [TestMethod]
    public void ToBinaryString()
    {
        byte v1 = 0x01;
        byte v127 = 0x7F;
        byte vMin = byte.MinValue;
        byte vMax = byte.MaxValue;

        var v1BStr = v1.ToBinaryString();
        var v127BStr = v127.ToBinaryString();
        var vMinBStr = vMin.ToBinaryString();
        var vMaxBStr = vMax.ToBinaryString();

        Console.WriteLine($"v1:   {v1BStr} ({v1})");
        Console.WriteLine($"v127: {v127BStr} ({v127})");
        Console.WriteLine($"min:  {vMinBStr} ({vMin})");
        Console.WriteLine($"max:  {vMaxBStr} ({vMax})");

        Assert.AreEqual("b00000001", v1BStr);
        Assert.AreEqual("b01111111", v127BStr);
        Assert.AreEqual("b00000000", vMinBStr);
        Assert.AreEqual("b11111111", vMaxBStr);
    }

    [TestMethod]
    public void ToHexString()
    {
        byte v1 = 0x01;
        byte v127 = 0x7F;
        byte vMin = byte.MinValue;
        byte vMax = byte.MaxValue;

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

        Assert.AreEqual("0x01", v1HexStr);
        Assert.AreEqual("0x00000001", v1HexStrWide);
        Assert.AreEqual("0x7f", v127HexStr);
        Assert.AreEqual("0x00", vMinHexStr);
        Assert.AreEqual("0xff", vMaxHexStr);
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
