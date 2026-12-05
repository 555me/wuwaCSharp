using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MingSu.View;

public class DarkCoastDeliveryTipPanel : UiPanelBase
{
	private static class EComponent
	{
		public const int TipTexture = 0;

		public const int TipTitle = 1;

		public const int TipDesc = 2;

		public const int RewardCount = 3;

		public const int TrackBtn = 4;

		public const int LockItem = 5;

		public const int LockText = 6;

		public const int AchieveTip = 7;

		public const int ReceivedTip = 8;
	}

	private DarkCoastDeliveryLevelData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnClickTrackBtn)) };
	}

	public void RefreshUi(DarkCoastDeliveryLevelData data)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		DarkCoastDelivery config = data.Config;
		SetTextureShowUntilLoaded(config.TipIcon, GetTexture(0));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		config = data.Config;
		instance.SetLocalTextNew(text, config.TipName);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(2);
		config = data.Config;
		instance2.SetLocalTextNew(text2, config.TipDesc);
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? text3 = GetText(6);
		config = data.Config;
		instance3.SetLocalTextNew(text3, config.UnlockCondition);
		LguiUtil instance4 = LguiUtil.Instance;
		UUIText? text4 = GetText(3);
		config = data.Config;
		instance4.SetLocalTextNew(text4, "DarkShoreRewardNumber", new _003C_003Ez__ReadOnlySingleElementList<object>(config.RewardCount));
		MingSuDefine.EDarkCoastDeliveryLevelDataState darkCoastDeliveryGuardState = data.GetDarkCoastDeliveryGuardState();
		GetItem(5).SetUIActive(darkCoastDeliveryGuardState == MingSuDefine.EDarkCoastDeliveryLevelDataState.Lock);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(darkCoastDeliveryGuardState != MingSuDefine.EDarkCoastDeliveryLevelDataState.Lock);
		GetItem(7).SetUIActive(darkCoastDeliveryGuardState == MingSuDefine.EDarkCoastDeliveryLevelDataState.Passed);
		GetItem(8).SetUIActive(darkCoastDeliveryGuardState == MingSuDefine.EDarkCoastDeliveryLevelDataState.Received);
	}

	private void OnClickTrackBtn()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DarkCoastDelivery config = Data.Config;
		SkipTaskManager.RunByConfigId(config.JumpId);
	}
}
