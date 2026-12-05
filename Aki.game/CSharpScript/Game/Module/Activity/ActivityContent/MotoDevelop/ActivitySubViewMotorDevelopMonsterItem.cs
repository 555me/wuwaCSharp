using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotoDevelop;

public class ActivitySubViewMotorDevelopMonsterItem : GridProxyAbstract<ConditionTask>
{
	public ConditionTask? Data;

	public CommonItemSmallItemGrid? RewardItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBtnSelf)) };
	}

	protected override void OnStart()
	{
		RewardItem = new CommonItemSmallItemGrid();
		RewardItem.Initialize(((UActorComponent)GetItem(1)).GetOwner());
		RewardItem.BindOnExtendTogglePress((MediumItemGridExtendCallback callbackParameter) =>
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected I4, but got Unknown
			int id = Data.Id;
			ConditionTaskState status = Data.Status;
			switch ((int)status)
			{
			case 1:
				ActivityMotorDevelopController.Instance.RewardReceiveRequest(new List<int> { id });
				break;
			case 0:
			case 2:
				break;
			}
		});
	}

	private void OnClickBtnSelf()
	{
	}

	public override void Refresh(ConditionTask taskData, bool isSelected, int gridIndex)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Invalid comparison between Unknown and I4
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Invalid comparison between Unknown and I4
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected I4, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		Data = taskData;
		Nullable val = ActivityMotorDevelopConfig.Instance?.GetMotorDevelopTaskById(taskData.Id);
		if (!val.HasValue)
		{
			return;
		}
		int itemId = 0;
		int count = 0;
		MotorDevelopTask value = val.Value;
		using (IEnumerator<DicIntInt> enumerator = value.TaskRewardShowIter().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				DicIntInt current = enumerator.Current;
				itemId = current.Key;
				count = current.Value;
			}
		}
		TItem data = new TItem(new InventoryDefine.GetItemData(itemId, 0), count);
		RewardItem.Refresh(data);
		RewardItem.SetReceivedVisible((int)taskData.Status == 2);
		RewardItem.SetLockVisible((int)taskData.Status == 0);
		RewardItem.SetReceivableVisible((int)taskData.Status == 1);
		UUITexture texture = GetTexture(5);
		UUITexture texture2 = GetTexture(4);
		((UUIItem)texture).SetUIActive(false);
		((UUIItem)texture2).SetUIActive(false);
		ConditionTaskState status = taskData.Status;
		switch ((int)status)
		{
		case 1:
			((UUIItem)texture).SetUIActive(true);
			break;
		case 2:
			((UUIItem)texture2).SetUIActive(true);
			break;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		value = val.Value;
		instance.SetLocalTextNew(text, value.TaskName);
		GetText(3).SetText($"({taskData.Current}/{taskData.Target})", true);
	}
}
