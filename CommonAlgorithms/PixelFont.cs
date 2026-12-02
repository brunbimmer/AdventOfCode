/*
The six- and ten-row glyph data is from mstksg/advent-of-code-ocr, rawLetterforms1/rawLetterforms2:
https://github.com/mstksg/advent-of-code-ocr/blob/main/src/Advent/OCR/LetterMap.hs

Copyright Author name here (c) 2020
All rights reserved.
Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are met:
* Redistributions of source code must retain the above copyright
  notice, this list of conditions and the following disclaimer.
* Redistributions in binary form must reproduce the above
  copyright notice, this list of conditions and the following
  disclaimer in the documentation and/or other materials provided
  with the distribution.
* Neither the name of Author name here nor the names of other
  contributors may be used to endorse or promote products derived
  from this software without specific prior written permission.
THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS
"AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT
LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR
A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT
OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL,
SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT
LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE,
DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY
THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
(INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
*/
using System;
using System.Collections.Generic;
using System.Linq;

namespace CommonAlgorithms
{
    /// <summary>Recognizes pixel glyphs with optional empty columns between letters.</summary>
    public sealed class PixelFont
    {
        private readonly Dictionary<string, char> glyphs = new();
        public PixelFont(IEnumerable<(char Letter, string[] Rows)> alphabet)
        {
            foreach (var glyph in alphabet) glyphs.Add(string.Join("\n", glyph.Rows), glyph.Letter);
        }
        private static IEnumerable<string[]> Split(string[] rows)
        {
            if (rows.Length == 0) yield break;
            int width = rows[0].Length;
            if (rows.Any(row => row.Length != width)) throw new ArgumentException("Pixel rows must have equal widths.");
            bool Empty(int x) => rows.All(row => row[x] != '#');
            int column = 0;
            while (column < width)
            {
                while (column < width && Empty(column)) column++;
                int start = column;
                while (column < width && !Empty(column)) column++;
                if (start < column) yield return rows.Select(row => row.Substring(start, column - start)).ToArray();
            }
        }
        public bool TryDecode(string[] rows, out string text)
        {
            text = null;
            if (rows.Length == 0) return false;
            int width = rows[0].Length;
            if (rows.Any(row => row.Length != width)) throw new ArgumentException("Pixel rows must have equal widths.");
            var alphabet = glyphs.Select(glyph => (Letter: glyph.Value, Rows: glyph.Key.Split('\n')))
                .Where(glyph => glyph.Rows.Length == rows.Length).ToArray();
            // Match complete glyph shapes rather than splitting only at empty columns:
            // a five-column Y can touch the next letter in a five-column character cell.
            var suffixes = new string[width + 1];
            suffixes[width] = "";
            for (int column = width - 1; column >= 0; column--)
            {
                if (rows.All(row => row[column] != '#'))
                {
                    suffixes[column] = suffixes[column + 1];
                    continue;
                }
                foreach (var glyph in alphabet)
                {
                    int glyphWidth = glyph.Rows[0].Length;
                    if (column + glyphWidth > width || suffixes[column + glyphWidth] == null) continue;
                    bool matches = true;
                    for (int y = 0; y < rows.Length && matches; y++)
                        for (int x = 0; x < glyphWidth; x++)
                            if ((rows[y][column + x] == '#') != (glyph.Rows[y][x] == '#')) { matches = false; break; }
                    if (!matches) continue;
                    suffixes[column] = glyph.Letter + suffixes[column + glyphWidth];
                    break;
                }
            }
            text = suffixes[0];
            return !string.IsNullOrEmpty(text);
        }
        private static PixelFont BuildAdventFont()
        {
            string[] rows = {
                "..##...#####...####..######.######..####..#....#....###.#....#.#......#....#.#####..#####..#....#.######",
                ".#..#..#....#.#....#.#......#......#....#.#....#.....#..#...#..#......##...#.#....#.#....#.#....#......#",
                "#....#.#....#.#......#......#......#......#....#.....#..#..#...#......##...#.#....#.#....#..#..#.......#",
                "#....#.#....#.#......#......#......#......#....#.....#..#.#....#......#.#..#.#....#.#....#..#..#......#.",
                "#....#.#####..#......#####..#####..#......######.....#..##.....#......#.#..#.#####..#####....##......#..",
                "######.#....#.#......#......#......#..###.#....#.....#..##.....#......#..#.#.#......#..#.....##.....#...",
                "#....#.#....#.#......#......#......#....#.#....#.....#..#.#....#......#..#.#.#......#...#...#..#...#....",
                "#....#.#....#.#......#......#......#....#.#....#.#...#..#..#...#......#...##.#......#...#...#..#..#.....",
                "#....#.#....#.#....#.#......#......#...##.#....#.#...#..#...#..#......#...##.#......#....#.#....#.#.....",
                "#....#.#####...####..######.#.......###.#.#....#..###...#....#.######.#....#.#......#....#.#....#.######",
            };
            var alphabet = "ABCEFGHJKLNPRXZ".Zip(Split(rows), (letter, glyph) => (letter, glyph)).ToList();
            // Six-row pixel letters used by the display and image puzzles.
            string[] small = {
                ".##..###...##..####.####..##..#..#.###...##.#..#.#.....##..###..###...###.#..#.#...#.####",
                "#..#.#..#.#..#.#....#....#..#.#..#..#.....#.#.#..#....#..#.#..#.#..#.#....#..#.#...#....#",
                "#..#.###..#....###..###..#....####..#.....#.##...#....#..#.#..#.#..#.#....#..#..#.#....#.",
                "####.#..#.#....#....#....#.##.#..#..#.....#.#.#..#....#..#.###..###...##..#..#...#....#..",
                "#..#.#..#.#..#.#....#....#..#.#..#..#..#..#.#.#..#....#..#.#....#.#.....#.#..#...#...#...",
                "#..#.###...##..####.#.....###.#..#.###..##..#..#.####..##..#....#..#.###...##....#...####",
            };
            alphabet.AddRange("ABCEFGHIJKLOPRSUYZ".Zip(Split(small), (letter, glyph) => (letter, glyph)));
            // The public Day 10 example uses an eight-row H and I.
            alphabet.Add(('H', new[] { "#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#", "#...#" }));
            alphabet.Add(('I', new[] { "###", ".#.", ".#.", ".#.", ".#.", ".#.", ".#.", "###" }));
            return new PixelFont(alphabet);
        }
        public static PixelFont AdventOfCode { get; } = BuildAdventFont();
    }
}
