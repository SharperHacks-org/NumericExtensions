// Copyright and trademark notices at the end of this file.

using System.Numerics;
using System.Runtime.CompilerServices;

namespace SharperHacks.CoreLibs.NumericExtensions;

public static class UInt128Extensions
{
    extension(UInt128 val)
    {
        // Get the minimum number bits needed to represent the value.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int MinBits() // => val == 0 ? 1 : BitOperations.Log2(val) + 1;
        {
            if (val == 0) return 1;

            int count = 0;

            var n = val;
            while (n != 0)
            {
                n >>= 1;
                count++;
            }

            return count;
        }

        // Get the number of bits that are set to 1.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int PopCount()
        {
            var lsv = BitOperations.PopCount((UInt64)(val & UInt64.MaxValue));
            var msv = BitOperations.PopCount((UInt64)((val >> 64) & UInt64.MaxValue));

            return lsv + msv;
        }

        // Rotate left extension for UInt128 type.
        //
        // Params:
        //  [count]
        //
        // Returns: [val] rotated [count] bits to the left.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [CLSCompliant(false)]
        public UInt128 RotateLeft(int count)
        {
            count &= 0x7F;
            return (UInt128)((val << count) | (val >> (128 - count)));
        }

        // Rotate right extension for uint128 type.
        //
        // Params:
        //  [count]
        //
        // Returns: [val] rotated [count] bits to the right.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [CLSCompliant(false)]
        public UInt128 RotateRight(int count)
        {
            count &= 0x7F;
            return (UInt128)((val >> count) | (val << (128 - count)));
        }

        // Convert to binary string.
        //
        // Params:
        //  [prefix]
        //   Whether to add the "0x" prefix to the string.
        //  [width]
        //   Minimum width. Set to zero to disable padding.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string ToBinaryString(bool prefix = true, int width = 128) =>
            ToString<UInt128>.Binary(val,  prefix, width);

        // Convert to hex string.
        //
        // Params:
        //  [prefix]
        //   Whether to add the "0x" prefix to the string.
        //  [width]
        //   Minimum width. Set to zero to disable padding.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string ToHexString(bool prefix = true, int width = 32) =>
            ToString<UInt128>.Hex(val, prefix, width);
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
