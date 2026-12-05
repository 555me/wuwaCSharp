using System;
using Aki.Config;
using Aki.Protocol;

public class PinballWeaponData
{
	public int Id;

	public int IncId;

	public int FuncValue;

	public int RoleId;

	public int MainEntryId;

	public int SubEntryId;

	public int Quality;

	public string Name = "";

	public int Type;

	public string Icon = "";

	public int[] PropList = Array.Empty<int>();

	public bool IsSelected;

	public int PersonType;

	public void Phrase(PinballWeapon info)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		Id = info.ConfigId;
		IncId = info.IncrId;
		FuncValue = info.FuncValue;
		RoleId = info.RoleId;
		SubEntryId = info.SubEntryId;
		Nullable pinballWeaponConfigById = PinballConfig.Instance.GetPinballWeaponConfigById(Id);
		if (!pinballWeaponConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)332, (ELogAuthor)88, "武器配置不存在", new ReadOnlySpan<(string, object)>(("Id", (object)Id)));
			return;
		}
		PinballWeaponConfig value = pinballWeaponConfigById.Value;
		MainEntryId = value.MainEntry;
		value = pinballWeaponConfigById.Value;
		Quality = value.QualityId;
		value = pinballWeaponConfigById.Value;
		Name = value.Name;
		value = pinballWeaponConfigById.Value;
		Type = value.Type;
		value = pinballWeaponConfigById.Value;
		Icon = value.Icon;
		value = pinballWeaponConfigById.Value;
		PersonType = value.PersonType;
		value = pinballWeaponConfigById.Value;
		int propListLength = value.PropListLength;
		PropList = new int[propListLength];
		for (int i = 0; i < propListLength; i++)
		{
			value = pinballWeaponConfigById.Value;
			int num = value.PropList(i);
			PropList[i] = num;
		}
	}

	public bool GetCanDecompose()
	{
		if (!GetIsLock())
		{
			return RoleId == 0;
		}
		return false;
	}

	public void SetIsLock(bool lockVal)
	{
		if (lockVal)
		{
			FuncValue |= 1;
		}
		else
		{
			FuncValue &= -2;
		}
	}

	public bool GetIsLock()
	{
		return (FuncValue & 1) > 0;
	}

	public bool GetIsPersonWeapon()
	{
		return PersonType > 0;
	}
}
