using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageTaskItem : GridProxyAbstract<VillageInfrLimitTaskData>
{
	private VillageInfrLimitTaskData? Data;

	private Action<VillageInfrLimitTaskData>? OnClickConfirmCb;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardScroll;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnClickConfirm)) };
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(2), () => new CommonItemSmallItemGrid());
	}

	public override void Refresh(VillageInfrLimitTaskData data, bool isSelected, int gridIndex)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable infrActivityTaskConfig = VillageInfrConfig.Instance.GetInfrActivityTaskConfig(Data.ConfigId);
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(Data.TaskReward);
		RewardScroll.RefreshByData(dropPackagePreviewItemList);
		ConditionTaskState status = data.Status;
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(false);
		((UUIItem)GetText(5)).SetUIActive((int)status == 0);
		((UUIItem)GetSprite(6)).SetUIActive((int)status == 2);
		GetItem(7).SetUIActive((int)status == 1);
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive((int)status == 1);
		UUIText? text = GetText(0);
		InfrV2Reward value = infrActivityTaskConfig.Value;
		text.ShowTextNew(value.Desc);
		GetText(1).SetText($"{Data.Current}/{Data.Target}", true);
	}

	public void SetOnClickConfirm(Action<VillageInfrLimitTaskData>? callback)
	{
		OnClickConfirmCb = callback;
	}

	private void OnClickConfirm()
	{
		OnClickConfirmCb?.Invoke(Data);
	}
}
