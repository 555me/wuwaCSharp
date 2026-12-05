using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LordGymRecordItem : UiPanelBase, IGridProxy<LordGym>
{
	private class ERecordComponents
	{
		public const int TxtBoss = 0;

		public const int TxtLevel = 1;

		public const int TxtTime = 2;

		public const int PnlHLayout = 3;

		public const int TxtNoneRecord = 4;

		public const int PnlLock = 5;

		public const int TxtLock = 6;

		public const int TexBossIcon = 7;
	}

	private GenericLayout<RoleItem, RoleBrief>? RoleLayout;

	public IScrollViewDelegate<IGridProxy<LordGym>, LordGym>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		RoleLayout = new GenericLayout<RoleItem, RoleBrief>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateRoleItem);
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public void Refresh(LordGym data, bool isSelected, int gridIndex)
	{
		if (data.MonsterListLength == 0)
		{
			return;
		}
		int num = data.MonsterList(0);
		if (num == 0)
		{
			return;
		}
		string bossIconPath = GetBossIconPath(data.Id);
		SetTextureByPath(bossIconPath, GetTexture(7));
		string monsterName = MonsterInfoConfig.Instance.GetMonsterName(num);
		GetText(0).SetText(monsterName, true);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_InstanceDungeonRecommendLevel_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(data.MonsterLevel.ToString()));
		bool lordGymIsUnLock = LordGymModel.Instance.GetLordGymIsUnLock(data.Id);
		bool lastGymFinish = LordGymModel.Instance.GetLastGymFinish(data.Id);
		LordGymModel.Instance.LordGymRecord.TryGetValue(data.Id, out LordGymPassRecord value);
		bool flag = value != null;
		bool uIActive = !lordGymIsUnLock || !lastGymFinish;
		bool uIActive2 = (lordGymIsUnLock & lastGymFinish) && !flag;
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "PrefabTextItem_LordLocked_Text");
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "PrefabTextItem_LordNorecord_Text");
		GetItem(5).SetUIActive(uIActive);
		((UUIItem)GetText(4)).SetUIActive(uIActive2);
		((UUIItem)GetText(2)).SetUIActive(flag & lordGymIsUnLock);
		RoleLayout.SetActive(flag);
		if ((lordGymIsUnLock & flag) && value != null)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(TimeUtil.Instance.GetTimeString(value.PassTime), true);
			}
			RoleLayout.RefreshByData(GetRoleItemData(value));
		}
	}

	private List<RoleBrief> GetRoleItemData(LordGymPassRecord recordData)
	{
		List<RoleBrief> list = new List<RoleBrief>(3);
		for (int i = 0; i < 3; i++)
		{
			if (i < recordData.RoleIds.Count)
			{
				list.Add(recordData.RoleIds[i]);
				continue;
			}
			RoleBrief val = RoleBrief.Create();
			val.RoleId = -1;
			val.Level = 1;
			list.Add(val);
		}
		return list;
	}

	private string GetBossIconPath(int gymId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<LordGymEntrance> lordGymEntranceAllConfig = LordGymConfig.Instance.GetLordGymEntranceAllConfig();
		int num = 0;
		if (lordGymEntranceAllConfig != null)
		{
			foreach (LordGymEntrance item in lordGymEntranceAllConfig)
			{
				LordGymEntrance current = item;
				int[] array = current.LordGymList();
				if (array == null)
				{
					continue;
				}
				bool flag = false;
				int[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					if (array2[i] == gymId)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					num = current.Id;
					break;
				}
			}
		}
		if (num == 0)
		{
			return "";
		}
		IReadOnlyList<SilentAreaDetection> allSilentAreaDetection = AdventureGuideConfig.Instance.GetAllSilentAreaDetection();
		if (allSilentAreaDetection != null)
		{
			foreach (SilentAreaDetection item2 in allSilentAreaDetection)
			{
				SilentAreaDetection current2 = item2;
				if (current2.Secondary == 61 && current2.AdditionalId == num)
				{
					return current2.BigIcon;
				}
			}
		}
		return "";
	}

	public object GetKey(LordGym data, int gridIndex)
	{
		return data.Id;
	}

	private RoleItem CreateRoleItem()
	{
		return new RoleItem();
	}
}
