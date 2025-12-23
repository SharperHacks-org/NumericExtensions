// Copyright and trademark notices at the end of this file.

using System.Numerics;
using System.Runtime.CompilerServices;

namespace SharperHacks.CoreLibs.NumericExtensions;

public static class UInt16Extensions
{
    extension(UInt16 val)
    {
        // Get the minimum number bits needed to represent the value.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int MinBits() => val == 0 ? 1 : BitOperations.Log2(val) + 1;

        // Get the number of bits that are set to 1.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int PopCount() => BitOperations.PopCount(val);

        // Rotate left extension for uint16 type.
        //
        // Params:
        //  [val]
        //  [count]
        //
        // Returns: [val] rotated [count] bits to the left.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [CLSCompliant(false)]
        public UInt16 RotateLeft(int count)
        {
            count &= 0x0F; // // count & 16
            return (UInt16)((val << count) | (val >> (16 - count)));
        }

        // Rotate right extension for uint16 type.
        //
        // Params:
        //  [val]
        //  [count]
        //
        // Returns: [val] rotated [count] bits to the right.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [CLSCompliant(false)]
        public UInt16 RotateRight(int count)
        {
            count &= 0x0F; // // count % 16
            return (UInt16)((val >> count) | (val << (16 - count)));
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
        public string ToBinaryString(bool prefix = true, int width = 16) =>
            ToString<UInt16>.Binary(val, prefix, width);

        // Convert to hex string.
        //
        // Params:
        //  [prefix]
        //   Whether to add the "0x" prefix to the string.
        //  [width]
        //   Minimum width. Set to zero to disable padding.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string ToHexString(bool prefix = true, int width = 4) =>
            ToString<UInt16>.Hex(val, prefix, width);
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

