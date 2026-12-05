using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class Code54 : CodeNBase
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, int[]> CodeTable = new Dictionary<string, int[]>
	{
		{
			"+",
			new int[4] { 1, 0, 0, 0 }
		},
		{
			"-",
			new int[4] { 1, 0, 0, 1 }
		},
		{
			"0",
			new int[4] { 1, 0, 0, 2 }
		},
		{
			"1",
			new int[4] { 1, 0, 1, 0 }
		},
		{
			"2",
			new int[4] { 1, 0, 1, 1 }
		},
		{
			"3",
			new int[4] { 1, 0, 1, 2 }
		},
		{
			"4",
			new int[4] { 1, 0, 2, 0 }
		},
		{
			"5",
			new int[4] { 1, 0, 2, 1 }
		},
		{
			"6",
			new int[4] { 1, 0, 2, 2 }
		},
		{
			"7",
			new int[4] { 1, 1, 0, 0 }
		},
		{
			"8",
			new int[4] { 1, 1, 0, 1 }
		},
		{
			"9",
			new int[4] { 1, 1, 0, 2 }
		},
		{
			"a",
			new int[4] { 1, 1, 1, 0 }
		},
		{
			"b",
			new int[4] { 1, 1, 1, 1 }
		},
		{
			"c",
			new int[4] { 1, 1, 1, 2 }
		},
		{
			"d",
			new int[4] { 1, 1, 2, 0 }
		},
		{
			"e",
			new int[4] { 1, 1, 2, 1 }
		},
		{
			"f",
			new int[4] { 1, 1, 2, 2 }
		},
		{
			"g",
			new int[4] { 1, 2, 0, 0 }
		},
		{
			"h",
			new int[4] { 1, 2, 0, 1 }
		},
		{
			"i",
			new int[4] { 1, 2, 0, 2 }
		},
		{
			"j",
			new int[4] { 1, 2, 1, 0 }
		},
		{
			"k",
			new int[4] { 1, 2, 1, 1 }
		},
		{
			"l",
			new int[4] { 1, 2, 1, 2 }
		},
		{
			"m",
			new int[4] { 1, 2, 2, 0 }
		},
		{
			"n",
			new int[4] { 1, 2, 2, 1 }
		},
		{
			"o",
			new int[4] { 1, 2, 2, 2 }
		},
		{
			"p",
			new int[4] { 2, 0, 0, 0 }
		},
		{
			"q",
			new int[4] { 2, 0, 0, 1 }
		},
		{
			"r",
			new int[4] { 2, 0, 0, 2 }
		},
		{
			"s",
			new int[4] { 2, 0, 1, 0 }
		},
		{
			"t",
			new int[4] { 2, 0, 1, 1 }
		},
		{
			"u",
			new int[4] { 2, 0, 1, 2 }
		},
		{
			"v",
			new int[4] { 2, 0, 2, 0 }
		},
		{
			"w",
			new int[4] { 2, 0, 2, 1 }
		},
		{
			"x",
			new int[4] { 2, 0, 2, 2 }
		},
		{
			"y",
			new int[4] { 2, 1, 0, 0 }
		},
		{
			"z",
			new int[4] { 2, 1, 0, 1 }
		},
		{
			"A",
			new int[4] { 2, 1, 0, 2 }
		},
		{
			"B",
			new int[4] { 2, 1, 1, 0 }
		},
		{
			"C",
			new int[4] { 2, 1, 1, 1 }
		},
		{
			"D",
			new int[4] { 2, 1, 1, 2 }
		},
		{
			"E",
			new int[4] { 2, 1, 2, 0 }
		},
		{
			"F",
			new int[4] { 2, 1, 2, 1 }
		},
		{
			"G",
			new int[4] { 2, 1, 2, 2 }
		},
		{
			"H",
			new int[4] { 2, 2, 0, 0 }
		},
		{
			"I",
			new int[4] { 2, 2, 0, 1 }
		},
		{
			"J",
			new int[4] { 2, 2, 0, 2 }
		},
		{
			"K",
			new int[4] { 2, 2, 1, 0 }
		},
		{
			"L",
			new int[4] { 2, 2, 1, 1 }
		},
		{
			"M",
			new int[4] { 2, 2, 1, 2 }
		},
		{
			"N",
			new int[4] { 2, 2, 2, 0 }
		},
		{
			"O",
			new int[4] { 2, 2, 2, 1 }
		},
		{
			"P",
			new int[4] { 2, 2, 2, 2 }
		}
	};

	public override Dictionary<string, int[]> GetCodeTable()
	{
		return CodeTable;
	}

	public override int SingleCodeLength()
	{
		return 5;
	}

	public override int SupportCharCount()
	{
		return 52;
	}
}
