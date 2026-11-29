using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.BattleUi.Views;

namespace CSharpScript.Game.Module.BattleUi;

public class BuffItemInfo : IStaticVariableResetter
{
	public int SortId;

	public int Priority;

	public Nullable BuffCueConfig;

	public IActiveBuff? SingleBuff;

	public HashSet<long> BuffHandleSet = new HashSet<long>();

	public BuffItemBase? BuffItem;

	private static int Increment;

	static BuffItemInfo()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Increment = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		Increment = 0;
	}

	public static int GenSortId()
	{
		Increment++;
		return Increment;
	}

	public static int Compare(BuffItemInfo a, BuffItemInfo b)
	{
		int num = b.Priority - a.Priority;
		if (num == 0)
		{
			return b.SortId - a.SortId;
		}
		return num;
	}

	public void Clear()
	{
		SingleBuff = null;
		BuffHandleSet.Clear();
		BuffItem = null;
	}
}
