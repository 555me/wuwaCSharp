using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class Code64 : CodeNBase
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, int[]> CodeTable = new Dictionary<string, int[]>
	{
		{
			"+",
			new int[7] { 1, 0, 0, 0, 0, 0, 0 }
		},
		{
			"-",
			new int[7] { 1, 0, 0, 0, 0, 0, 1 }
		},
		{
			"0",
			new int[7] { 1, 0, 0, 0, 0, 1, 0 }
		},
		{
			"1",
			new int[7] { 1, 0, 0, 0, 0, 1, 1 }
		},
		{
			"2",
			new int[7] { 1, 0, 0, 0, 1, 0, 0 }
		},
		{
			"3",
			new int[7] { 1, 0, 0, 0, 1, 0, 1 }
		},
		{
			"4",
			new int[7] { 1, 0, 0, 0, 1, 1, 0 }
		},
		{
			"5",
			new int[7] { 1, 0, 0, 0, 1, 1, 1 }
		},
		{
			"6",
			new int[7] { 1, 0, 0, 1, 0, 0, 0 }
		},
		{
			"7",
			new int[7] { 1, 0, 0, 1, 0, 0, 1 }
		},
		{
			"8",
			new int[7] { 1, 0, 0, 1, 0, 1, 0 }
		},
		{
			"9",
			new int[7] { 1, 0, 0, 1, 0, 1, 1 }
		},
		{
			"a",
			new int[7] { 1, 0, 0, 1, 1, 0, 0 }
		},
		{
			"b",
			new int[7] { 1, 0, 0, 1, 1, 0, 1 }
		},
		{
			"c",
			new int[7] { 1, 0, 0, 1, 1, 1, 0 }
		},
		{
			"d",
			new int[7] { 1, 0, 0, 1, 1, 1, 1 }
		},
		{
			"e",
			new int[7] { 1, 0, 1, 0, 0, 0, 0 }
		},
		{
			"f",
			new int[7] { 1, 0, 1, 0, 0, 0, 1 }
		},
		{
			"g",
			new int[7] { 1, 0, 1, 0, 0, 1, 0 }
		},
		{
			"h",
			new int[7] { 1, 0, 1, 0, 0, 1, 1 }
		},
		{
			"i",
			new int[7] { 1, 0, 1, 0, 1, 0, 0 }
		},
		{
			"j",
			new int[7] { 1, 0, 1, 0, 1, 0, 1 }
		},
		{
			"k",
			new int[7] { 1, 0, 1, 0, 1, 1, 0 }
		},
		{
			"l",
			new int[7] { 1, 0, 1, 0, 1, 1, 1 }
		},
		{
			"m",
			new int[7] { 1, 0, 1, 1, 0, 0, 0 }
		},
		{
			"n",
			new int[7] { 1, 0, 1, 1, 0, 0, 1 }
		},
		{
			"o",
			new int[7] { 1, 0, 1, 1, 0, 1, 0 }
		},
		{
			"p",
			new int[7] { 1, 0, 1, 1, 0, 1, 1 }
		},
		{
			"q",
			new int[7] { 1, 0, 1, 1, 1, 0, 0 }
		},
		{
			"r",
			new int[7] { 1, 0, 1, 1, 1, 0, 1 }
		},
		{
			"s",
			new int[7] { 1, 0, 1, 1, 1, 1, 0 }
		},
		{
			"t",
			new int[7] { 1, 0, 1, 1, 1, 1, 1 }
		},
		{
			"u",
			new int[7] { 1, 1, 0, 0, 0, 0, 0 }
		},
		{
			"v",
			new int[7] { 1, 1, 0, 0, 0, 0, 1 }
		},
		{
			"w",
			new int[7] { 1, 1, 0, 0, 0, 1, 0 }
		},
		{
			"x",
			new int[7] { 1, 1, 0, 0, 0, 1, 1 }
		},
		{
			"y",
			new int[7] { 1, 1, 0, 0, 1, 0, 0 }
		},
		{
			"z",
			new int[7] { 1, 1, 0, 0, 1, 0, 1 }
		},
		{
			"A",
			new int[7] { 1, 1, 0, 0, 1, 1, 0 }
		},
		{
			"B",
			new int[7] { 1, 1, 0, 0, 1, 1, 1 }
		},
		{
			"C",
			new int[7] { 1, 1, 0, 1, 0, 0, 0 }
		},
		{
			"D",
			new int[7] { 1, 1, 0, 1, 0, 0, 1 }
		},
		{
			"E",
			new int[7] { 1, 1, 0, 1, 0, 1, 0 }
		},
		{
			"F",
			new int[7] { 1, 1, 0, 1, 0, 1, 1 }
		},
		{
			"G",
			new int[7] { 1, 1, 0, 1, 1, 0, 0 }
		},
		{
			"H",
			new int[7] { 1, 1, 0, 1, 1, 0, 1 }
		},
		{
			"I",
			new int[7] { 1, 1, 0, 1, 1, 1, 0 }
		},
		{
			"J",
			new int[7] { 1, 1, 0, 1, 1, 1, 1 }
		},
		{
			"K",
			new int[7] { 1, 1, 1, 0, 0, 0, 0 }
		},
		{
			"L",
			new int[7] { 1, 1, 1, 0, 0, 0, 1 }
		},
		{
			"M",
			new int[7] { 1, 1, 1, 0, 0, 1, 0 }
		},
		{
			"N",
			new int[7] { 1, 1, 1, 0, 0, 1, 1 }
		},
		{
			"O",
			new int[7] { 1, 1, 1, 0, 1, 0, 0 }
		},
		{
			"P",
			new int[7] { 1, 1, 1, 0, 1, 0, 1 }
		},
		{
			"Q",
			new int[7] { 1, 1, 1, 0, 1, 1, 0 }
		},
		{
			"R",
			new int[7] { 1, 1, 1, 0, 1, 1, 1 }
		},
		{
			"S",
			new int[7] { 1, 1, 1, 1, 0, 0, 0 }
		},
		{
			"T",
			new int[7] { 1, 1, 1, 1, 0, 0, 1 }
		},
		{
			"U",
			new int[7] { 1, 1, 1, 1, 0, 1, 0 }
		},
		{
			"V",
			new int[7] { 1, 1, 1, 1, 0, 1, 1 }
		},
		{
			"W",
			new int[7] { 1, 1, 1, 1, 1, 0, 0 }
		},
		{
			"X",
			new int[7] { 1, 1, 1, 1, 1, 0, 1 }
		},
		{
			"Y",
			new int[7] { 1, 1, 1, 1, 1, 1, 0 }
		},
		{
			"Z",
			new int[7] { 1, 1, 1, 1, 1, 1, 1 }
		}
	};

	public override Dictionary<string, int[]> GetCodeTable()
	{
		return CodeTable;
	}

	public override int SingleCodeLength()
	{
		return 8;
	}

	public override int SupportCharCount()
	{
		return 62;
	}
}
