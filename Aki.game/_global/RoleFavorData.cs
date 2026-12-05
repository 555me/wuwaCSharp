using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class RoleFavorData(int roleId) : RoleModuleDataBase(roleId)
{
	protected int Level;

	protected int Exp;

	private readonly Dictionary<EFavorContentType, FavorItemInfo[]> FavorItemMap = new Dictionary<EFavorContentType, FavorItemInfo[]>();

	public int GetFavorLevel()
	{
		return Level;
	}

	public void SetFavorLevel(int level)
	{
		Level = level;
	}

	public int GetFavorExp()
	{
		return Exp;
	}

	public void SetFavorExp(int exp)
	{
		Exp = exp;
		EventSystem.Instance.Emit(EEventName.RoleFavorExpChange);
	}

	public void UpdateRoleFavorData(EFavorContentType favorContentType, FavorItem[] favorItemList)
	{
		FavorItemMap[favorContentType] = BuildFavorItemInfoList(favorItemList);
	}

	public void UpdateUnlockId(FavorItemType favorItemType, int roleId, int itemId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		EFavorContentType value = GetClientFavorTabType(favorItemType).Value;
		FavorItemInfo[] array = FavorItemMap[value];
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			FavorItemInfo favorItemInfo = array[i];
			if (favorItemInfo.Id == itemId)
			{
				favorItemInfo.Status = EFavorItemStatus.ItemUnLocked;
			}
		}
		EventSystem.Instance.Emit(EEventName.UpdateRoleFavorData, RoleId);
		EventSystem.Instance.Emit(EEventName.UnLockRoleFavorItem, roleId, itemId);
	}

	public void UpdateCanUnlockId(FavorItemType favorItemType, int itemId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		EFavorContentType value = GetClientFavorTabType(favorItemType).Value;
		FavorItemInfo[] array = (FavorItemMap.TryGetValue(value, out FavorItemInfo[] value2) ? value2 : null);
		if (array == null)
		{
			List<FavorItemInfo> list = new List<FavorItemInfo>();
			list.Add(new FavorItemInfo(itemId, EFavorItemStatus.ItemCanUnLock));
			FavorItemMap[value] = list.ToArray();
			return;
		}
		int num = array.Length;
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			FavorItemInfo favorItemInfo = array[i];
			if (favorItemInfo.Id == itemId)
			{
				flag = true;
				favorItemInfo.Status = EFavorItemStatus.ItemCanUnLock;
				break;
			}
		}
		if (!flag)
		{
			List<FavorItemInfo> list2 = new List<FavorItemInfo>(array);
			list2.Add(new FavorItemInfo(itemId, EFavorItemStatus.ItemCanUnLock));
			FavorItemMap[value] = list2.ToArray();
		}
		EventSystem.Instance.Emit(EEventName.UpdateRoleFavorData, RoleId);
	}

	private FavorItemInfo[] BuildFavorItemInfoList(FavorItem[] favorItem)
	{
		List<FavorItemInfo> list = new List<FavorItemInfo>();
		int num = favorItem.Length;
		for (int i = 0; i < num; i++)
		{
			FavorItem favorItem2 = favorItem[i];
			list.Add(BuildFavorItemInfo(favorItem2));
		}
		return list.ToArray();
	}

	private FavorItemInfo BuildFavorItemInfo(FavorItem favorItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		EFavorItemStatus? clientFavorItemStatus = GetClientFavorItemStatus(favorItem.Status);
		return new FavorItemInfo(favorItem.Id, clientFavorItemStatus.Value);
	}

	public EFavorItemStatus GetFavorItemState(int id, EFavorContentType type)
	{
		FavorItemInfo[] array = (FavorItemMap.TryGetValue(type, out FavorItemInfo[] value) ? value : null);
		if (array == null)
		{
			return EFavorItemStatus.ItemLocked;
		}
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			FavorItemInfo favorItemInfo = array[i];
			if (favorItemInfo.Id == id)
			{
				return favorItemInfo.Status;
			}
		}
		return EFavorItemStatus.ItemLocked;
	}

	public EFavorItemStatus? GetClientFavorItemStatus(FavorItemStatus favorItemStatus)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		EFavorItemStatus? result = null;
		if ((int)favorItemStatus == 0)
		{
			result = EFavorItemStatus.ItemLocked;
		}
		else if ((int)favorItemStatus == 1)
		{
			result = EFavorItemStatus.ItemCanUnLock;
		}
		else if ((int)favorItemStatus == 2)
		{
			result = EFavorItemStatus.ItemUnLocked;
		}
		return result;
	}

	public EFavorContentType? GetClientFavorTabType(FavorItemType favorItemType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((int)favorItemType == 0)
		{
			return EFavorContentType.Voice;
		}
		if ((int)favorItemType == 1)
		{
			return EFavorContentType.ExperienceStory;
		}
		if ((int)favorItemType == 2)
		{
			return EFavorContentType.PreciousItem;
		}
		return null;
	}

	public bool IsExistCanUnlockFavorItem()
	{
		foreach (EFavorContentType key in FavorItemMap.Keys)
		{
			if (IsFavorItemCanUnlock(key))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsFavorItemCanUnlock(EFavorContentType favorContentType)
	{
		if (favorContentType == EFavorContentType.Action)
		{
			return MotionModel.Instance.IfRoleMotionCanUnlock(RoleId);
		}
		FavorItemInfo[] array = (FavorItemMap.TryGetValue(favorContentType, out FavorItemInfo[] value) ? value : null);
		if (array == null)
		{
			return false;
		}
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			if (array[i].Status == EFavorItemStatus.ItemCanUnLock)
			{
				return true;
			}
		}
		return false;
	}

	public int[] GetUnlockActionIndexList()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		FavorItemInfo[] array = (FavorItemMap.TryGetValue(EFavorContentType.Action, out FavorItemInfo[] value) ? value : null);
		if (array == null)
		{
			return list.ToArray();
		}
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			FavorItemInfo favorItemInfo = array[i];
			if (favorItemInfo.Status == EFavorItemStatus.ItemUnLocked)
			{
				Nullable motionConfig = MotionConfig.Instance.GetMotionConfig(favorItemInfo.Id);
				Motion value2 = motionConfig.Value;
				list.Add(value2.Sort);
			}
		}
		return list.ToArray();
	}
}
