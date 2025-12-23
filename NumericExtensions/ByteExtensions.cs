// Copyright and trademark notices at the end of this file.

using System.Numerics;
using System.Runtime.CompilerServices;

namespace SharperHacks.CoreLibs.NumericExtensions;

public static class ByteExtensions
{
    extension(byte val)
    {
        // Get the minimum number bits needed to represent the value.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int MinBits() => val == 0 ? 1 : BitOperations.Log2(val) + 1;

        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int PopCount() => BitOperations.PopCount(val);

        // Rotate left extension for byte type.
        //
        // Params:
        //  [val]
        //  [count]
        //
        // Returns: [val] rotated [count] bits to the left.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte RotateLeft(int count)
        {
            count &= 0x07; // count % 8
            return (byte)((val << count) | (val >> (8 - count)));
        }

        // Rotate right extension for byte type.
        //
        // Params:
        //  [val]
        //  [count]
        //
        // Returns: [val] rotated [count] bits to the right.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte RotateRight(int count)
        {
            count &= 0x07; // count % 8
            return (byte)((val >> count) | (val << (8 - count)));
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
        public string ToBinaryString(bool prefix = true, int width = 8) =>
            ToString<byte>.Binary(val, prefix, width);

        // Convert to hex string.
        //
        // Params:
        //  [prefix]
        //   Whether to add the "0x" prefix to the string.
        //  [width]
        //   Minimum width. Set to zero to disable padding.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string ToHexString(bool prefix = true, int width = 2) =>
            ToString<byte>.Hex(val, prefix, width);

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
