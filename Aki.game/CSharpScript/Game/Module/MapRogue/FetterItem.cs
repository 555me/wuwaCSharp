using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class FetterItem : GridProxyAbstract<IRogueBattleRoleBondUpdateInfo>
{
	protected IRogueBattleRoleBondUpdateInfo Data;

	protected GenericLayout<MapRogueFetterStarLvItem, IFetterStarLvData>? StarLvLayout;

	public Action<IRogueBattleRoleBondUpdateInfo>? OpenMenuFunc;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIHorizontalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnFetterClick)) };
	}

	protected override void OnStart()
	{
		StarLvLayout = new GenericLayout<MapRogueFetterStarLvItem, IFetterStarLvData>((UUILayoutBase)(object)GetHorizontalLayout(4), OnCreateItem);
	}

	public override void Refresh(IRogueBattleRoleBondUpdateInfo data, bool isSelected, int gridIndex)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RoleBondInfo newRoleBondInfo = data.NewRoleBondInfo;
		UUITexture texture = GetTexture(2);
		UUIText text = GetText(6);
		UUIText text2 = GetText(3);
		UUISprite sprite = GetSprite(1);
		if (newRoleBondInfo.ConfigId == 0)
		{
			((UUIItem)texture).SetUIActive(false);
			((UUIItem)text).SetUIActive(false);
			return;
		}
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(newRoleBondInfo.ConfigId);
		Nullable bondLvConfigByLv = RogueBattleConfig.Instance.GetBondLvConfigByLv(newRoleBondInfo.Level);
		if (!rogueResBond.HasValue || !bondLvConfigByLv.HasValue)
		{
			return;
		}
		RogueResBond value = rogueResBond.Value;
		SetTextureShowUntilLoaded(value.Icon, texture);
		bool flag = newRoleBondInfo.Level == 0;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
		RogueResBondLv value2 = bondLvConfigByLv.Value;
		FColor color = FColor.FromHex(value2.LvColor);
		((UUIItem)sprite).SetColor(color);
		((UUIItem)sprite).SetUIActive(newRoleBondInfo.Level > 0);
		bool flag2 = newRoleBondInfo.Level == 0;
		val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(flag2, ref val);
		LguiUtil instance = LguiUtil.Instance;
		value = rogueResBond.Value;
		instance.SetLocalTextNew(text2, value.Name);
		text.SetText(newRoleBondInfo.CurStar.ToString(), true);
		((UUIItem)text).SetUIActive(true);
		List<IFetterStarLvData> list = new List<IFetterStarLvData>();
		value = rogueResBond.Value;
		List<DicIntInt> list2 = new List<DicIntInt>(value.StarMapIter());
		list2.Sort((DicIntInt a, DicIntInt b) => a.Key - b.Key);
		if (list2.Count > 0)
		{
			DicIntInt val2 = list2[list2.Count - 1];
			int key = val2.Key;
			foreach (DicIntInt item2 in list2)
			{
				DicIntInt current = item2;
				int key2 = current.Key;
				int value3 = current.Value;
				FetterStarLvData item = new FetterStarLvData
				{
					StageLv = key2,
					StageStarLv = value3,
					CurrentLv = newRoleBondInfo.Level,
					MaxLv = key
				};
				list.Add(item);
			}
			StarLvLayout.RefreshByData(list, null, playGridAnim: true);
		}
		else
		{
			StarLvLayout.SetActive(bActive: false);
		}
	}

	private MapRogueFetterStarLvItem OnCreateItem()
	{
		return new MapRogueFetterStarLvItem();
	}

	public void SetButtonActive(bool bActive)
	{
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(bActive);
	}

	private void OnBtnFetterClick()
	{
		OpenMenuFunc?.Invoke(Data);
	}
}
