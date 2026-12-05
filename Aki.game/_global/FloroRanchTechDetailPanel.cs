using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchTechDetailPanel : UiPanelBase
{
	private class EComponents
	{
		public const int TxtName = 0;

		public const int SpriteIcon = 1;

		public const int TxtDesc = 2;

		public const int TxtCost = 3;

		public const int ItemUnlockBtn = 4;

		public const int ItemUnlockPanel = 5;

		public const int ItemLockPanel = 6;

		public const int PanelCost = 7;

		public const int SpriteIconBg = 8;

		public const int SpriteIconBgLock = 9;
	}

	public FloroRanchTechnologyData? Data;

	private ButtonItem? UnlockBtn;

	public Action<string> UnlockSuccessCallback = (string textId) =>
	{
	};

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(2),
			ViewType = ETermExplanationViewType.Side,
			AttachDirection = ETermExplanationViewAttachDirection.Left,
			AttachItem = GetRootItem(),
			Style = ETermExplanationViewStyle.FloroRanch,
			ReportType = ETermExplanationReportType.FloroRanch
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
		UnlockBtn = new ButtonItem(GetItem(4));
		UnlockBtn.SetFunction(OnClickBtnUnlock);
	}

	protected override void OnBeforeDestroy()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(2));
	}

	public void Refresh(FloroRanchTechnologyData data)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		SetSpriteByPath(data.Icon, GetSprite(1), setSize: false);
		UUISprite sprite = GetSprite(1);
		bool flag = !data.IsUnLock;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.Des);
		FloroRanchActivityData? activityData = FloroRanchModel.Instance.GetActivityData();
		int technologyCoinNum = activityData.GetTechnologyCoinNum();
		UUIText text = GetText(3);
		text.SetText(data.Cost.ToString(), true);
		bool flag2 = technologyCoinNum < data.Cost;
		val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
		GetItem(7).SetUIActive(!data.IsUnLock);
		bool flag3 = activityData.IsPreNodeAllUnlock(data);
		UnlockBtn?.SetUiActive(!data.IsUnLock & flag3);
		UnlockBtn?.SetRedDotVisible((technologyCoinNum >= data.Cost && !data.IsUnLock) & flag3);
		GetItem(6).SetUIActive(!flag3);
		GetItem(5).SetUIActive(data.IsUnLock);
		UUISprite? sprite2 = GetSprite(8);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(data.IsUnLock);
		}
		UUISprite? sprite3 = GetSprite(9);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(!data.IsUnLock);
		}
	}

	private void OnClickBtnUnlock(int _)
	{
		if (FloroRanchModel.Instance.GetActivityData().GetTechnologyCoinNum() < Data.Cost)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_200003_Text");
			return;
		}
		FloroRanchController.Instance.RequestUnlockTechPoint(Data.Id, (FloroRanchUnlockTechPointResponse response) =>
		{
			Refresh(Data);
			UnlockSuccessCallback?.Invoke(Data.Des);
		});
	}
}
