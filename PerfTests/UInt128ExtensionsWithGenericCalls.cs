// Copyright and trademark notices at the end of this file.

using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace SharperHacks.CoreLibs.NumericExtensions.PerfTests;

internal static class UInt128ExtensionsWithGenericCalls
{
    extension(UInt128 val)
    {
        // Convert to a binary string with 'b' prefix.
        //
        // Params:
        //  [prefix]
        //   Whether to add the "0x" prefix to the string.
        //  [width]
        //   Minimum width. Set to zero to disable padding.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal string ToBinaryStringGeneric(bool prefix = true, int width = 128) =>
            ToString<UInt128>.Binary(val, prefix, width);

        // Convert to hex string.
        //
        // Params:
        //  [prefix]
        //   Whether to add the "0x" prefix to the string.
        //  [width]
        //   Minimum width. Set to zero to disable padding.
        //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string ToHexStringGeneric(bool prefix = true, int width = 32) =>
            ToString<UInt128>.Hex(val, prefix, width);
    }
}

internal static class ToString<T> where T : INumber<T>
{
    internal static string Binary(T value, bool prefix, int width) =>
        prefix
            ? $"b{value.ToString($"b{width}", CultureInfo.InvariantCulture)}"
            : value.ToString($"b{width}", CultureInfo.InvariantCulture);

    internal static string Hex(T value, bool prefix, int width) =>
            prefix
            ? $"0x{value.ToString($"x{width}", CultureInfo.InvariantCulture)}"
            : value.ToString($"x{width}", CultureInfo.InvariantCulture);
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
