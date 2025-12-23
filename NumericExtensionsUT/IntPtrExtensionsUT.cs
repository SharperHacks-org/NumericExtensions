// Copyright and trademark notices at the end of this file.

using SharperHacks.CoreLibs.NumericExtensions;

using System.Diagnostics.CodeAnalysis;

namespace NumericExtensionsUT;

[ExcludeFromCodeCoverage]
[TestClass]
public class IntPtrExtensionsUT
{
    [TestMethod]
    public void PopCount()
    {
        var min = IntPtr.MinValue;
        var max = IntPtr.MaxValue;

        Console.WriteLine($"Min: {min} {min.ToBinaryString()}");
        Console.WriteLine($"Max: {max:x}");

        var zeroBits = IntPtr.Zero.PopCount();
        var minBits = min.PopCount();
        var maxBits = max.PopCount();

        Assert.AreEqual(0, zeroBits);
        Assert.AreEqual(1, minBits);
        Assert.AreEqual(63, maxBits);
    }

    [TestMethod]
    public void ToBinaryString()
    {
        UIntPtr v1 = 0x01;
        UIntPtr v127 = 0x7F;
        UIntPtr vMin = UIntPtr.MinValue;
        UIntPtr vMax = UIntPtr.MaxValue;

        var v1BStr = v1.ToBinaryString();
        var v127BStr = v127.ToBinaryString();
        var vMinBStr = vMin.ToBinaryString();
        var vMaxBStr = vMax.ToBinaryString();

        Console.WriteLine(v1BStr);
        Console.WriteLine(v127BStr);
        Console.WriteLine($"{vMinBStr} ({vMin})");
        Console.WriteLine($"{vMaxBStr} ({vMax})");

        if (UIntPtr.Size > 4)
        {
            Assert.AreEqual("b0000000000000000000000000000000000000000000000000000000000000001", v1BStr);
            Assert.AreEqual("b0000000000000000000000000000000000000000000000000000000001111111", v127BStr);
            Assert.AreEqual("b0000000000000000000000000000000000000000000000000000000000000000", vMinBStr);
            Assert.AreEqual("b1111111111111111111111111111111111111111111111111111111111111111", vMaxBStr);
        }
        else
        {
            // Untested.
            Assert.AreEqual("b00000000000000000000000000000001", v1BStr);
            Assert.AreEqual("b00000000000000000000000001111111", v127BStr);
            Assert.AreEqual("b10000000000000000000000000000000", vMinBStr);
            Assert.AreEqual("b01111111111111111111111111111111", vMaxBStr);
        }
    }

    [TestMethod]
    public void ToHexString()
    {
        IntPtr v1 = 0x01;
        IntPtr v127 = 0x7F;
        IntPtr vMin = IntPtr.MinValue;
        IntPtr vMax = IntPtr.MaxValue;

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

        if (IntPtr.Size > 4)
        {
            Assert.AreEqual("0x0000000000000001", v1HexStr);
            Assert.AreEqual("0x00000001", v1HexStrWide);
            Assert.AreEqual("0x7f", v127HexStr);
            Assert.AreEqual("0x8000000000000000", vMinHexStr);
            Assert.AreEqual("0x7fffffffffffffff", vMaxHexStr);
        }
        else
        {
            // ToDo: Test this.
            Assert.AreEqual("0x00000001", v1HexStr);
            Assert.AreEqual("0x00000001", v1HexStrWide);
            Assert.AreEqual("0x7f", v127HexStr);
            Assert.AreEqual("0x00000000", vMinHexStr);
            Assert.AreEqual("0x7fffffff", vMaxHexStr);
        }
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
