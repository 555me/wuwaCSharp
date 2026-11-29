using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class Code12 : CodeNBase
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, int[]> CodeTable = new Dictionary<string, int[]>
	{
		{
			"+",
			new int[4] { 2, 0, 0, 0 }
		},
		{
			"-",
			new int[4] { 2, 0, 0, 1 }
		},
		{
			"0",
			new int[4] { 2, 0, 1, 0 }
		},
		{
			"1",
			new int[4] { 2, 0, 1, 1 }
		},
		{
			"2",
			new int[4] { 2, 1, 0, 0 }
		},
		{
			"3",
			new int[4] { 2, 1, 0, 1 }
		},
		{
			"4",
			new int[4] { 2, 1, 1, 0 }
		},
		{
			"5",
			new int[4] { 2, 1, 1, 1 }
		},
		{
			"6",
			new int[4] { 2, 0, 2, 0 }
		},
		{
			"7",
			new int[4] { 2, 0, 2, 1 }
		},
		{
			"8",
			new int[4] { 2, 1, 2, 0 }
		},
		{
			"9",
			new int[4] { 2, 1, 2, 1 }
		}
	};

	public override Dictionary<string, int[]> GetCodeTable()
	{
		return CodeTable;
	}

	public override int SingleCodeLength()
	{
		return 4;
	}

	public override int SupportCharCount()
	{
		return 10;
	}
}
