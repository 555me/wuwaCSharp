using System;
using System.Collections.Generic;

public class WeaponMeshVisibleHelper
{
	public Dictionary<EWeaponExtraVisibleType, WeaponVisibleState> WeaponVisibleTable { get; } = new Dictionary<EWeaponExtraVisibleType, WeaponVisibleState>();

	public EWeaponBaseVisibleType DefaultVisibleType { get; set; }

	public WeaponVisibleState DefaultVisibleState { get; } = new WeaponVisibleState();

	public WeaponVisibleTagHelper WeaponHiddenTag { get; } = new WeaponVisibleTagHelper();

	public WeaponVisibleTagHelper WeaponVisibleTag { get; } = new WeaponVisibleTagHelper();

	public CharacterWeapon Owner { get; }

	public WeaponMeshVisibleHelper(CharacterWeapon owner)
	{
		Owner = owner;
	}

	public void InitBaseTable(EWeaponBaseVisibleType normalType)
	{
		DefaultVisibleType = normalType;
		WeaponVisibleState value = new WeaponVisibleState(isHidden: false, active: false);
		WeaponVisibleTable[EWeaponExtraVisibleType.LowCustom] = value;
		WeaponVisibleState value2 = new WeaponVisibleState(isHidden: false, active: false, 1);
		WeaponVisibleTable[EWeaponExtraVisibleType.HighCustom] = value2;
		WeaponVisibleState value3 = new WeaponVisibleState(isHidden: false, active: false, 2);
		WeaponVisibleTable[EWeaponExtraVisibleType.ExtraTag] = value3;
	}

	public void InitTagHelper(BaseTagComponent tagComp, string visibleTagNames, Action<bool, CharacterWeapon> visibleCallBack, string hiddenTagNames, Action<bool, CharacterWeapon> hiddenCallBack)
	{
		WeaponVisibleTag.Init(Owner, tagComp, visibleTagNames?.Split('#'), visibleCallBack);
		WeaponHiddenTag.Init(Owner, tagComp, hiddenTagNames?.Split('#'), hiddenCallBack);
	}

	public void ClearTagHelper()
	{
		WeaponVisibleTag.Clear();
		WeaponHiddenTag.Clear();
	}

	public bool RequestAndUpdateHiddenInGame(bool bHidden, bool isNormal = true, EWeaponExtraVisibleType type = EWeaponExtraVisibleType.LowCustom)
	{
		bool result = false;
		switch (DefaultVisibleType)
		{
		case EWeaponBaseVisibleType.Normal:
			result = bHidden;
			if (isNormal)
			{
				DefaultVisibleState.IsHidden = bHidden;
			}
			break;
		case EWeaponBaseVisibleType.AlwaysHidden:
			result = true;
			if (isNormal)
			{
				DefaultVisibleState.IsHidden = true;
			}
			break;
		}
		if (!isNormal && WeaponVisibleTable.TryGetValue(type, out WeaponVisibleState value))
		{
			value.IsHidden = bHidden;
		}
		WeaponVisibleState hiddenInGameByExtraVisibleType = GetHiddenInGameByExtraVisibleType();
		if (hiddenInGameByExtraVisibleType != null)
		{
			if (((hiddenInGameByExtraVisibleType.Priority == 0) & isNormal) && hiddenInGameByExtraVisibleType.Active)
			{
				hiddenInGameByExtraVisibleType.Active = false;
			}
			else
			{
				result = hiddenInGameByExtraVisibleType.IsHidden;
			}
		}
		return result;
	}

	public void EnableHiddenInGameByExtraVisibleType(EWeaponExtraVisibleType type, bool newEnable)
	{
		if (WeaponVisibleTable.TryGetValue(type, out WeaponVisibleState value))
		{
			value.Active = newEnable;
		}
	}

	private WeaponVisibleState? GetHiddenInGameByExtraVisibleType()
	{
		int num = -1;
		WeaponVisibleState result = null;
		foreach (WeaponVisibleState value in WeaponVisibleTable.Values)
		{
			if (value.Active && value.Priority > num)
			{
				num = value.Priority;
				result = value;
			}
		}
		return result;
	}
}
