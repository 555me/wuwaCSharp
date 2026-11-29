using System;
using System.Collections.Generic;

public class SpecialItemDefine : IStaticVariableResetter
{
	public enum ESpecialItemEquipType
	{
		Equipped,
		Portable,
		FragmentMemory
	}

	public enum ESpecialItemType
	{
		EntityCamera = 70140001
	}

	public static Dictionary<ESpecialItemType, Type> specialItemLogic;

	public static HashSet<ESpecialItemType> SpecialItemIdSet;

	static SpecialItemDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		specialItemLogic = new Dictionary<ESpecialItemType, Type> { 
		{
			ESpecialItemType.EntityCamera,
			typeof(SpecialItemLogicEntityCamera)
		} };
		SpecialItemIdSet = new HashSet<ESpecialItemType> { ESpecialItemType.EntityCamera };
	}

	public static void ResetStaticDefaultValue()
	{
		specialItemLogic = null;
		SpecialItemIdSet = null;
	}
}
