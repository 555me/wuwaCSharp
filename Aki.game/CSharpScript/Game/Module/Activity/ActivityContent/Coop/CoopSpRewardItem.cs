using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopSpRewardItem : GridProxyAbstract<CoopSpRewardData>
{
	private CoopSpRewardData? CurrentData;

	public Action OnRewardBtnClick = () =>
	{
	};

	private CommonItemSmallItemGrid? RewardItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickRewardBtn)) };
	}

	protected override void OnStart()
	{
		RewardItem = new CommonItemSmallItemGrid();
		RewardItem.Initialize(((UActorComponent)GetItem(2)).GetOwner());
	}

	public override void Refresh(CoopSpRewardData data, bool isSelected, int gridIndex)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		CoopSpReward value = data.GetConfig.Value;
		instance.SetLocalTextNew(text, value.ShowText);
		ActivityModel instance2 = ActivityModel.Instance;
		object obj;
		if (instance2 == null)
		{
			obj = null;
		}
		else
		{
			value = CurrentData.GetConfig.Value;
			obj = instance2.GetActivityById(value.ActivityId);
		}
		int curTotalCoopLevel = (obj as CoopActivityData).GetCurTotalCoopLevel();
		value = data.GetConfig.Value;
		int value2 = Math.Min(curTotalCoopLevel, value.RoleLevelSum);
		UUIText? text2 = GetText(1);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral("/<color=#b4aaca>");
		value = data.GetConfig.Value;
		defaultInterpolatedStringHandler.AppendFormatted(value.RoleLevelSum);
		defaultInterpolatedStringHandler.AppendLiteral("</color>");
		text2.SetText(defaultInterpolatedStringHandler.ToStringAndClear(), true);
		RewardConfig instance3 = RewardConfig.Instance;
		value = data.GetConfig.Value;
		TItem tItem = instance3.GetDropPackagePreviewItemList(value.Reward)[0];
		RewardItem.RefreshByConfigId(tItem.ItemData.ItemId, tItem.Count, null, data.State == ECoopSpRewardState.Done);
		RefreshRewardState(data.State);
	}

	private void RefreshRewardState(ECoopSpRewardState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = state == ECoopSpRewardState.Reward;
		bool uIActive2 = state == ECoopSpRewardState.Done;
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(uIActive);
		((UUIItem)GetSprite(4)).SetUIActive(uIActive2);
		GetItem(5).SetUIActive(state == ECoopSpRewardState.Lock);
	}

	private void OnClickRewardBtn()
	{
		if (CurrentData != null)
		{
			OnRewardBtnClick();
		}
	}
}
