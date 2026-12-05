using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryEquipItemData : HonamiStoryItemDataBase
{
	protected int MainPropLibraryId = -1;

	protected List<int> OriBuffTempId = new List<int>();

	protected List<int> ChildBuffTempId = new List<int>();

	protected int GroupId = -1;

	protected int RoleId = -1;

	protected int RoleEnhance = -1;

	protected int BaseEnhance = -1;

	protected int WeaponTag = -1;

	protected int WeaponEnhance = -1;

	public override void Init(HonamiStoryItemInfo itemInfo)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		base.Init(itemInfo);
		HonamiStoryEquipItemInfo honamiStoryEquipItemInfo = itemInfo.HonamiStoryEquipItemInfo;
		if (honamiStoryEquipItemInfo != null)
		{
			MainPropLibraryId = honamiStoryEquipItemInfo.MainPropLibraryId;
			OriBuffTempId = new List<int>((IEnumerable<int>)honamiStoryEquipItemInfo.OriBuffTempId);
			ChildBuffTempId = new List<int>((IEnumerable<int>)honamiStoryEquipItemInfo.ChildBuffTempId);
			Nullable config = GetConfig();
			HonamiStoryEquip value = config.Value;
			RoleId = value.RoleId;
			value = config.Value;
			GroupId = value.GroupId;
			value = config.Value;
			BaseEnhance = value.EnhanceLevel;
			value = config.Value;
			WeaponTag = value.Tag;
			value = config.Value;
			WeaponEnhance = value.TagEnhanceLevel;
			value = config.Value;
			RoleEnhance = value.RoleEnhanceLevel;
		}
	}

	public Nullable GetConfig()
	{
		return HonamiStoryConfig.Instance.GetHonamiStoryEquip(GetItemId());
	}

	public int GetRoleId()
	{
		return RoleId;
	}

	public int GetGroupId()
	{
		return GroupId;
	}

	public int GetBaseEnhance()
	{
		return BaseEnhance;
	}

	public int GetWeaponTag()
	{
		return WeaponTag;
	}

	public int GetWeaponEnhance()
	{
		return WeaponEnhance;
	}

	public int GetRoleEnhance()
	{
		return RoleEnhance;
	}

	public int[] GetMainPropList()
	{
		return HonamiStoryConfig.Instance.GetHonamiStoryPropLibrary(MainPropLibraryId);
	}

	public List<string> GetOriBuffDescList()
	{
		List<string> list = new List<string>();
		foreach (int item in OriBuffTempId)
		{
			string honamiStoryBuffTempDescFromLibrary = HonamiStoryConfig.Instance.GetHonamiStoryBuffTempDescFromLibrary(item);
			if (honamiStoryBuffTempDescFromLibrary != null)
			{
				list.Add(honamiStoryBuffTempDescFromLibrary);
			}
		}
		return list;
	}

	public List<IHonamiStoryTipsBuffInfo> GetBuffTempIdList(bool fromTeamView = false)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		List<IHonamiStoryTipsBuffInfo> list = new List<IHonamiStoryTipsBuffInfo>();
		Nullable config = GetConfig();
		HonamiStoryEquip value = config.Value;
		int? num;
		if (value.RoleId != 0)
		{
			value = config.Value;
			num = value.RoleId;
		}
		else
		{
			num = null;
		}
		int? roleId = num;
		value = config.Value;
		int? num2;
		if (value.Tag != 0)
		{
			value = config.Value;
			num2 = value.Tag;
		}
		else
		{
			num2 = null;
		}
		int? tagId = num2;
		foreach (int item2 in OriBuffTempId)
		{
			int? honamiStoryBuffTempLibrary = HonamiStoryConfig.Instance.GetHonamiStoryBuffTempLibrary(item2);
			if (honamiStoryBuffTempLibrary.HasValue)
			{
				HonamiStoryTipsBuffInfo item = new HonamiStoryTipsBuffInfo
				{
					BuffId = honamiStoryBuffTempLibrary.Value,
					TagId = tagId,
					RoleId = roleId,
					FromTeamView = fromTeamView
				};
				list.Add(item);
			}
		}
		return list;
	}

	public List<string> GetChildBuffDescList()
	{
		List<string> list = new List<string>();
		foreach (int item in ChildBuffTempId)
		{
			string honamiStoryBuffTempDescFromLibrary = HonamiStoryConfig.Instance.GetHonamiStoryBuffTempDescFromLibrary(item);
			if (honamiStoryBuffTempDescFromLibrary != null)
			{
				list.Add(honamiStoryBuffTempDescFromLibrary);
			}
		}
		return list;
	}
}
