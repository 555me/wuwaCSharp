using System.Collections.Generic;
using UnrealEngine;

public class LordGymThirdBossItem : LordGymLordEntranceItem
{
	private class EComponent
	{
		public const int ItemToggle = 3;

		public const int NewItem = 4;

		public const int NormalItem = 5;

		public const int NoneItem = 6;

		public const int BossIconSprite = 7;
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((4, typeof(UUIItem)));
		ComponentRegisterInfos.Add((5, typeof(UUIItem)));
		ComponentRegisterInfos.Add((6, typeof(UUIItem)));
		ComponentRegisterInfos.Add((7, typeof(UUISprite)));
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		if (data == 0)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUIExtendToggle? extendToggle = GetExtendToggle(3);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)2, false, false, false);
			}
			return;
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIItem? item4 = GetItem(5);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
		List<int> lordGymEntranceWithNewTag = LordGymModel.Instance.GetLordGymEntranceWithNewTag();
		UUIItem? item5 = GetItem(4);
		if (item5 != null)
		{
			item5.SetUIActive(lordGymEntranceWithNewTag.Contains(data));
		}
		SetSpriteByPath(StringUtils.Format("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity30/LordGym/SP_BossTogBgDecoration{0}.SP_BossTogBgDecoration{1}", new string[2]
		{
			data.ToString(),
			data.ToString()
		}), GetSprite(7), setSize: true);
		base.Refresh(data, isSelected, gridIndex);
	}
}
