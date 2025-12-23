// Copyright and trademark notices at the end of this file.

using SharperHacks.CoreLibs.NumericExtensions;

using System.Diagnostics.CodeAnalysis;

namespace NumericExtensionsUT;

[ExcludeFromCodeCoverage]
[TestClass]
public class UInt32ExtensionsUT
{
    static readonly UInt32 ui1 = 0x01;
    static readonly string ui1Str = ui1.ToBinaryString();

    [TestMethod]
    public void MinBits()
    {
        UInt32 min = byte.MinValue;
        UInt32 max = byte.MaxValue;
        UInt32 middle = 127;

        Assert.AreEqual(1, min.MinBits());
        Assert.AreEqual(8, max.MinBits());
        Assert.AreEqual(7, middle.MinBits());
    }

    [TestMethod]
    public void PopCount()
    {
        var min = UInt32.MinValue;
        var max = UInt32.MaxValue;

        Console.WriteLine($"Min: {min}");
        Console.WriteLine($"Max: {max:x}");

        var minBits = min.PopCount();
        var maxBits = max.PopCount();

        Assert.AreEqual(0, minBits);
        Assert.AreEqual(sizeof(UInt32) * 8, maxBits);
    }

    [TestMethod]
    public void RotateLeft()
    {
        var ui1Rot32 = ui1.RotateLeft(32);
        var ui1Rot33 = ui1.RotateLeft(33);
        Console.WriteLine($"RotateLeft({ui1Str}, 32) == {ui1Rot32.ToBinaryString()}");
        Console.WriteLine($"RotateLeft({ui1Str}, 33) == {ui1Rot33.ToBinaryString()}");

        Assert.AreEqual((UInt32)0x01, ui1Rot32);
        Assert.AreEqual((UInt32)0x02, ui1Rot33);
    }

    [TestMethod]
    public void RotateRight()
    {
        var ui1Rot32 = ui1.RotateRight(32);
        var ui1Rot33 = ui1.RotateRight(33);

        Console.WriteLine($"RotateRight({ui1Str}, 32) == {ui1Rot32.ToBinaryString()}");
        Console.WriteLine($"RotateRight({ui1Str}, 33) == {ui1Rot33.ToBinaryString()}");

        Assert.AreEqual((UInt32)0x01, ui1Rot32);
        Assert.AreEqual((UInt32)0x80000000, ui1Rot33);
    }

    [TestMethod]
    public void ToBinaryString()
    {
        UInt32 v1 = 0x01;
        UInt32 v127 = 0x7F;
        UInt32 vMin = UInt32.MinValue;
        UInt32 vMax = UInt32.MaxValue;

        var v1BStr = v1.ToBinaryString();
        var v127BStr = v127.ToBinaryString();
        var vMinBStr = vMin.ToBinaryString();
        var vMaxBStr = vMax.ToBinaryString();

        Console.WriteLine($"v1:   {v1BStr} ({v1})");
        Console.WriteLine($"v127: {v127BStr} ({v127})");
        Console.WriteLine($"min:  {vMinBStr} ({vMin})");
        Console.WriteLine($"max:  {vMaxBStr} ({vMax})");

        Assert.AreEqual("b00000000000000000000000000000001", v1BStr);
        Assert.AreEqual("b00000000000000000000000001111111", v127BStr);
        Assert.AreEqual("b00000000000000000000000000000000", vMinBStr);
        Assert.AreEqual("b11111111111111111111111111111111", vMaxBStr);
    }

    [TestMethod]
    public void ToHexString()
    {
        UInt32 v1 = 0x01;
        UInt32 v127 = 0x7F;
        UInt32 vMin = UInt32.MinValue;
        UInt32 vMax = UInt32.MaxValue;

        var v1HexStr = v1.ToHexString();
        var v1HexStrWide = v1.ToHexString(width: 16);
        var v127HexStr = v127.ToHexString(width: 0);
        var vMinHexStr = vMin.ToHexString();
        var vMaxHexStr = vMax.ToHexString();

        Console.WriteLine(v1HexStr);
        Console.WriteLine(v1HexStrWide);
        Console.WriteLine(v127HexStr);
        Console.WriteLine(vMinHexStr);
        Console.WriteLine(vMaxHexStr);

        Assert.AreEqual("0x00000001", v1HexStr);
        Assert.AreEqual("0x0000000000000001", v1HexStrWide);
        Assert.AreEqual("0x7f", v127HexStr);
        Assert.AreEqual("0x00000000", vMinHexStr);
        Assert.AreEqual("0xffffffff", vMaxHexStr);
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
