// Copyright and trademark notices at the end of this file.

using SharperHacks.CoreLibs.NumericExtensions;

using System.Diagnostics.CodeAnalysis;

namespace NumericExtensionsUT;

[ExcludeFromCodeCoverage]
[TestClass]
public class UInt128ExtensionsUT
{
    static readonly UInt128 ull1 = 0x01;
    static readonly string ull1Str = ull1.ToBinaryString();

    [TestMethod]
    public void MinBits()
    {
        UInt128 min = byte.MinValue;
        UInt128 max = byte.MaxValue;
        UInt128 middle = 127;

        Assert.AreEqual(1, min.MinBits());
        Assert.AreEqual(8, max.MinBits());
        Assert.AreEqual(7, middle.MinBits());
    }

    [TestMethod]
    public void PopCount()
    {
        var min = UInt128.MinValue;
        var max = UInt128.MaxValue;

        Console.WriteLine($"Min: {min}");
        Console.WriteLine($"Max: {max:x}");

        var minBits = min.PopCount();
        var maxBits = max.PopCount();

        Assert.AreEqual(0, minBits);
        Assert.AreEqual(128, maxBits);
    }

    [TestMethod]
    public void RotateLeft()
    {
        var ull1Rot128 = ull1.RotateLeft(128);
        var ull1Rot129 = ull1.RotateLeft(129);

        Console.WriteLine($"RotateLeft({ull1Str}, 128) == {ull1Rot128.ToBinaryString()}");
        Console.WriteLine($"RotateLeft({ull1Str}, 129) == {ull1Rot129.ToBinaryString()}");

        Assert.AreEqual((UInt128)0x01, ull1Rot128);
        Assert.AreEqual((UInt128)0x02, ull1Rot129);
    }

    [TestMethod]
    public void RotateRight()
    {
        var ull1Rot128 = ull1.RotateRight(128);
        var ull1Rot129 = ull1.RotateRight(126);

        Console.WriteLine($"RotateRight({ull1Str}, 128) == {ull1Rot128.ToBinaryString()}");
        Console.WriteLine($"RotateRight({ull1Str}, 129) == {ull1Rot129.ToBinaryString()}");

        Assert.AreEqual((UInt128)0x01, ull1Rot128);
        Assert.AreEqual((UInt128)0x04, ull1Rot129);
    }

    [TestMethod]
    public void ToBinaryString()
    {
        UInt128 v1 = 0x01;
        UInt128 v127 = 0x7F;
        UInt128 vMin = UInt128.MinValue;
        UInt128 vMax = UInt128.MaxValue;

        var v1BStr = v1.ToBinaryString(width: 2);
        var v127BStr = v127.ToBinaryString(width: 8);
        var vMinBStr = vMin.ToBinaryString(width: 64);
        var vMaxBStr = vMax.ToBinaryString();

        Console.WriteLine(v1BStr);
        Console.WriteLine(v127BStr);
        Console.WriteLine($"{vMinBStr} ({vMin})");
        Console.WriteLine($"{vMaxBStr} ({vMax})");

        Assert.AreEqual("b01", v1BStr);
        Assert.AreEqual("b01111111", v127BStr);
        Assert.AreEqual("b0000000000000000000000000000000000000000000000000000000000000000", vMinBStr);
        Assert.AreEqual("b11111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111", vMaxBStr);
    }

    [TestMethod]
    public void ToHexString()
    {
        UInt128 v1 = 0x01;
        UInt128 v127 = 0x7F;
        UInt128 vMin = UInt128.MinValue;
        UInt128 vMax = UInt128.MaxValue;

        var v1HexStr = v1.ToHexString(width: 16);
        var v1HexStrWide = v1.ToHexString(width: 32);
        var v127HexStr = v127.ToHexString(width: 0);
        var vMinHexStr = vMin.ToHexString();
        var vMaxHexStr = vMax.ToHexString();

        Console.WriteLine(v1HexStr);
        Console.WriteLine(v1HexStrWide);
        Console.WriteLine(v127HexStr);
        Console.WriteLine($"{vMinHexStr} ({vMin})");
        Console.WriteLine($"{vMaxHexStr} ({vMax})");

        Assert.AreEqual("0x0000000000000001", v1HexStr);
        Assert.AreEqual("0x00000000000000000000000000000001", v1HexStrWide);
        Assert.AreEqual("0x7f", v127HexStr);
        Assert.AreEqual("0x00000000000000000000000000000000", vMinHexStr);
        Assert.AreEqual("0xffffffffffffffffffffffffffffffff", vMaxHexStr);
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
