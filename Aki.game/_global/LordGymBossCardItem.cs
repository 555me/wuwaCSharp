using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class LordGymBossCardItem(AActor? uiItem = null) : AutoAttachItem<int>(uiItem)
{
	private class ECardComponent
	{
		public const int Btn = 0;

		public const int Monster = 1;

		public const int Name = 2;

		public const int StarLayout = 3;

		public const int Star = 4;

		public const int New = 5;
	}

	private GenericLayout<LordGymLordStarItem, bool>? StarLayout;

	private List<bool> StarDataList = new List<bool>();

	private Action<int>? OnSelectedCallback;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private LordGymLordStarItem CreateStarItem()
	{
		return new LordGymLordStarItem();
	}

	public void BindOnSelected(Action<int> onSelected)
	{
		OnSelectedCallback = onSelected;
	}

	public override void OnSelect()
	{
		if (OnSelectedCallback != null)
		{
			OnSelectedCallback(GetCurrentShowItemIndex());
		}
	}

	protected override void OnUnSelect()
	{
	}

	protected override void OnMoveItem()
	{
	}

	protected override void OnRefreshItem(int id)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Nullable lordGymEntranceConfig = LordGymConfig.Instance.GetLordGymEntranceConfig(id);
		if (!lordGymEntranceConfig.HasValue)
		{
			return;
		}
		LordGymEntrance value = lordGymEntranceConfig.Value;
		if (value.LordGymListLength == 0)
		{
			return;
		}
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(value.LordGymList(0));
		if (!lordGymConfig.HasValue)
		{
			return;
		}
		LordGym value2 = lordGymConfig.Value;
		if (value2.MonsterListLength != 0)
		{
			MonsterInfo value3 = ConfigMonsterInfoById.GetConfig(value2.MonsterList(0), true).Value;
			LguiUtil.Instance.SetLocalTextNew(GetText(2), value3.Name);
			SetTextureByPath(value3.BigIcon, GetTexture(1));
			StarDataList.Clear();
			for (int i = 0; i < value.LordGymListLength; i++)
			{
				StarDataList.Add(LordGymModel.Instance.GetLordGymIsFinish(value.LordGymList(i)));
			}
			if (StarLayout == null)
			{
				StarLayout = new GenericLayout<LordGymLordStarItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateStarItem);
			}
			StarLayout.RefreshByData(StarDataList);
		}
	}
}
