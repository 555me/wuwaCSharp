using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Cook;

public class MaterialSelectionCacheData : IStaticVariableResetter
{
	public static List<ISelectedData>? TmpSelectedMaterialData;

	public static int MaterialTypeNum;

	private static int TmpIndex;

	private static int TmpNum;

	public static void SetMaterialSelectIndex(int index)
	{
		TmpIndex = index;
	}

	public static int GetMaterialSelectIndex()
	{
		return TmpIndex;
	}

	public static void SetMaterialUseNum(int num)
	{
		TmpNum = num;
	}

	public static int GetMaterialUseNum()
	{
		return TmpNum;
	}

	public static bool CheckCanSelected(int itemId)
	{
		return InventoryModel.Instance.GetCommonItemCount(itemId) >= GetMaterialUseNum();
	}

	static MaterialSelectionCacheData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TmpSelectedMaterialData = null;
		MaterialTypeNum = 0;
		TmpIndex = 0;
		TmpNum = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		TmpSelectedMaterialData = null;
		MaterialTypeNum = 0;
		TmpIndex = 0;
		TmpNum = 0;
	}
}
