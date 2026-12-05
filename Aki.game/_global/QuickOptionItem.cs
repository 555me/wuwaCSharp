using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class QuickOptionItem : GridProxyAbstract<BabelTowerQuick>
{
	private class EBuffItemSubComponent
	{
		public const int QuickItem = 0;

		public const int ColorSprite = 1;

		public const int TitleText = 2;

		public const int DescText = 3;

		public const int DeLevelArt = 4;

		public const int LockItem = 5;
	}

	public int QuickId;

	public Action<BabelTowerQuick, int>? OnQuickOptionClickWithIndex;

	private Nullable CurrentData;

	private bool IsLocked;

	public Nullable GetCurrentData()
	{
		return CurrentData;
	}

	private bool CheckIfLocked(BabelTowerQuick data)
	{
		for (int i = 0; i < data.BuffGroupLength; i++)
		{
			int key = data.BuffGroup(i);
			IBabelTowerSelectInfo? valueOrDefault = BabelTowerModel.Instance.DeTermSelectInfo.GetValueOrDefault(key);
			if (valueOrDefault != null && valueOrDefault.State == EBabelTowerDeTermState.Lock)
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIArtText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnQuickItemClick));
		BtnBindInfo = list2;
	}

	public UUIExtendToggle? GetQuickToggle()
	{
		return GetExtendToggle(0);
	}

	private void OnQuickItemClick(EToggleState state)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (IsLocked)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BabelQuickLevelUnlock");
			UUIExtendToggle extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
			}
		}
		else if ((int)state == 1)
		{
			OnQuickOptionClickWithIndex?.Invoke(CurrentData.Value, GridIndex);
		}
	}

	public override void Refresh(BabelTowerQuick data, bool isSelected, int gridIndex)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		QuickId = data.Id;
		CurrentData = data;
		IsLocked = CheckIfLocked(data);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.Des);
		SetDeLevelArt(data, isSelected);
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(IsLocked);
		}
	}

	private void SetDeLevelArt(BabelTowerQuick data, bool isSelected)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		UUIArtText artText = GetArtText(4);
		if (artText == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < data.BuffGroupLength; i++)
		{
			int id = data.BuffGroup(i);
			BabelTowerDeTerm babelTowerDeTerm = BabelTowerConfig.Instance.GetBabelTowerDeTerm(id);
			num += babelTowerDeTerm.Star;
		}
		artText.SetText(((num < 10) ? "0" : "") + num);
		Nullable val = BabelTowerModel.Instance.CalculateDifficultyConfigByStarNum(data.ActivityId, num);
		if (val.HasValue)
		{
			BabelTowerDifficulty valueOrDefault = val.GetValueOrDefault();
			FColor color = FColor.FromHex(valueOrDefault.TextBgColor);
			UUISprite? sprite = GetSprite(1);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(color);
			}
			SetDifficultyText(data.DifficultyTextKey);
		}
	}

	private void SetDifficultyText(string textKey)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textKey);
	}
}
