using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapFetterInfoItem : GridProxyAbstract<IRogueBattleMapFetterInfo>
{
	private GenericLayout<RogueBattleMapFetterInfoDescItem, IRogueBattleMapFetterDescInfo>? DescLayout;

	public readonly Dictionary<bool, string> BgColor = new Dictionary<bool, string>
	{
		{ true, "#D9CF86" },
		{ false, "#9B9A96" }
	};

	public readonly Dictionary<bool, string> TxtColor = new Dictionary<bool, string>
	{
		{ true, "#B8EB60" },
		{ false, "#C4C4C4" }
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		DescLayout = new GenericLayout<RogueBattleMapFetterInfoDescItem, IRogueBattleMapFetterDescInfo>((UUILayoutBase)(object)GetVerticalLayout(3), CreateItem);
	}

	protected override void OnBeforeDestroy()
	{
		DescLayout = null;
	}

	public override void Refresh(IRogueBattleMapFetterInfo data, bool isSelected, int gridIndex)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(data.ConfigId);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"Lv.{data.Level}", true);
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text2 = GetText(2);
		RogueResBond value = rogueResBond.Value;
		instance.SetLocalTextNew(text2, "RogueRes_Overall_Synergy_6", new _003C_003Ez__ReadOnlySingleElementList<object>(value.GetStarMap(data.Level).Value));
		List<IRogueBattleMapFetterDescInfo> list = new List<IRogueBattleMapFetterDescInfo>();
		int num = 0;
		value = rogueResBond.Value;
		foreach (DicIntIntArray item4 in value.BattleEffectIter())
		{
			DicIntIntArray current = item4;
			if (current.Key == data.Level)
			{
				RogueBattleMapFetterDescInfo rogueBattleMapFetterDescInfo = new RogueBattleMapFetterDescInfo();
				value = rogueResBond.Value;
				rogueBattleMapFetterDescInfo.TextId = value.FightEffectDesc(num);
				value = rogueResBond.Value;
				rogueBattleMapFetterDescInfo.Param = value.FightEffectDescParam(num);
				rogueBattleMapFetterDescInfo.IsReached = data.IsReached;
				rogueBattleMapFetterDescInfo.EffectType = ERogueResBondEffectType.Battle;
				RogueBattleMapFetterDescInfo item = rogueBattleMapFetterDescInfo;
				list.Add(item);
			}
			num++;
		}
		num = 0;
		value = rogueResBond.Value;
		foreach (DicIntInt item5 in value.ExploreEffectIter())
		{
			DicIntInt current2 = item5;
			if (current2.Key == data.Level)
			{
				RogueBattleMapFetterDescInfo rogueBattleMapFetterDescInfo2 = new RogueBattleMapFetterDescInfo();
				value = rogueResBond.Value;
				rogueBattleMapFetterDescInfo2.TextId = value.ExploreEffectDesc(num);
				value = rogueResBond.Value;
				rogueBattleMapFetterDescInfo2.Param = value.ExploreEffectDescParam(num);
				rogueBattleMapFetterDescInfo2.IsReached = data.IsReached;
				rogueBattleMapFetterDescInfo2.EffectType = ERogueResBondEffectType.Explore;
				RogueBattleMapFetterDescInfo item2 = rogueBattleMapFetterDescInfo2;
				list.Add(item2);
			}
			num++;
		}
		value = rogueResBond.Value;
		foreach (DicIntInt item6 in value.LinkEffectIter())
		{
			DicIntInt current3 = item6;
			if (current3.Key == data.Level)
			{
				int key = current3.Key;
				RogueBattleMapFetterDescInfo rogueBattleMapFetterDescInfo3 = new RogueBattleMapFetterDescInfo();
				value = rogueResBond.Value;
				rogueBattleMapFetterDescInfo3.TextId = value.GetLinkEffectDesc(key);
				value = rogueResBond.Value;
				rogueBattleMapFetterDescInfo3.Param = value.GetLinkEffectDescParam(key);
				rogueBattleMapFetterDescInfo3.IsReached = data.IsReached;
				rogueBattleMapFetterDescInfo3.EffectType = ERogueResBondEffectType.Link;
				RogueBattleMapFetterDescInfo item3 = rogueBattleMapFetterDescInfo3;
				list.Add(item3);
			}
		}
		DescLayout.RefreshByData(list);
		((UUIItem)GetSprite(0)).SetColor(FColor.FromHex(BgColor[data.IsReached]));
		((UUIItem)GetText(2)).SetColor(FColor.FromHex(TxtColor[data.IsReached]));
	}

	private RogueBattleMapFetterInfoDescItem CreateItem()
	{
		return new RogueBattleMapFetterInfoDescItem();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length < 3)
		{
			return null;
		}
		string text = configParams[2];
		if (text == "Star")
		{
			UUIItem guideUiItem = GetGuideUiItem("0");
			if (guideUiItem == null)
			{
				return null;
			}
			return new UUIItem[2] { guideUiItem, guideUiItem };
		}
		if (text == "Item")
		{
			if (configParams.Length < 4)
			{
				return null;
			}
			int num = int.Parse(configParams[3]);
			UUIItem val = DescLayout?.GetItemByIndex(num - 1);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
