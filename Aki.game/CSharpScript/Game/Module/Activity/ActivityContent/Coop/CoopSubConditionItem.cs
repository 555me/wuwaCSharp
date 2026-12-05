using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopSubConditionItem : GridProxyAbstract<CoopSubConditionDataBase>
{
	private CoopSubConditionDataBase? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnJumpClick)) };
	}

	public override void Refresh(CoopSubConditionDataBase data, bool isSelected, int gridIndex)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		GetItem(0).SetUIActive(!data.IsTaskDone());
		GetItem(2).SetUIActive(data.IsTaskDone());
		if (data.Target > 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(3), data.Title, new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				data.Current.ToString(),
				data.Target.ToString()
			}));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(3), data.Title);
		}
		GetText(3).SetFontOutlineColor(FColor.FromHex(data.IsTaskDone() ? "52402c" : "4836a0"));
		bool uIActive = data.IsShowJumpBtn();
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(uIActive);
	}

	private void OnJumpClick()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopTaskConfigById = CoopConfig.Instance.GetCoopTaskConfigById(Data.Id);
		switch (Data.TaskType)
		{
		case ECoopSubConditionType.ECoopProgressSubConditionData:
		{
			CoopTaskConfig value = coopTaskConfigById.Value;
			if (value.ItemId != 0)
			{
				value = coopTaskConfigById.Value;
				SkipTaskManager.RunByConfigId(840001, value.ItemId);
			}
			value = coopTaskConfigById.Value;
			if (value.Condition2MapId != 0)
			{
				value = coopTaskConfigById.Value;
				if (value.Condition2MarkId != 0)
				{
					Data?.OnJumpClick();
				}
			}
			break;
		}
		case ECoopSubConditionType.ECoopMapTaskSubConditionData1:
			Data?.OnJumpClick();
			break;
		case ECoopSubConditionType.ECoopMapTaskSubConditionData2:
			Data?.OnJumpClick();
			break;
		}
	}
}
