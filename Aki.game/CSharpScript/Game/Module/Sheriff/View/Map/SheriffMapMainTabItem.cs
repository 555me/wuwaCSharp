using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Map;

public class SheriffMapMainTabItem : GridProxyAbstract<ISheriffMainTabItemData>
{
	private static class EComponent
	{
		public const int Toggle = 0;

		public const int Text = 1;

		public const int Icon = 2;
	}

	private ISheriffMainTabItemData? Data;

	public Action<ISheriffMainTabItemData>? SelectCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggleSpriteTransition));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickItem));
		BtnBindInfo = list2;
	}

	private void OnClickItem(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 0)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
			if (Data != null)
			{
				SelectCallBack?.Invoke(Data);
			}
		}
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
		GetExtendToggle(0).bLockStateOnSelect = true;
		GetExtendToggle(0).OnUndeterminedClicked.Add((Action)OnUndeterminedClicked);
	}

	private void OnUndeterminedClicked()
	{
		OpenConditionView();
	}

	public override void Refresh(ISheriffMainTabItemData data, bool isSelected, int gridIndex)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		LguiUtil.Instance.TrySetLocalTextNew(GetText(1), data.TabTxt);
		string tabIcon = data.TabIcon;
		UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(2);
		EToggleTransitionState[] array = new EToggleTransitionState[6];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._7723512959E7AC842AB4353C8D2156604031425482D367DAB73DB105164F34FA));
		SetExtendToggleSpriteTransitionByStateList(tabIcon, uiExtendToggleSpriteTransition, array);
		if (data.IsLock == true)
		{
			GetExtendToggle(0).SetToggleStateForce((EToggleState)2, false, false, false);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)1, fireEvent, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, fireEvent, false, false);
	}

	public override object GetKey(ISheriffMainTabItemData data, int displayIndex)
	{
		return data.TabType;
	}

	public void OpenConditionView()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigFunctionConditionByFunctionId.GetConfig((int)Data.FunctionType, true);
		if (!config.HasValue)
		{
			return;
		}
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		ConditionConfig instance = ConditionConfig.Instance;
		FunctionCondition value = config.Value;
		int[] groupConditionIds = instance.GetGroupConditionIds(value.OpenConditionId);
		if (groupConditionIds == null)
		{
			return;
		}
		int[] array = groupConditionIds;
		foreach (int conditionId in array)
		{
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId);
			if (!conditionConfig.HasValue)
			{
				continue;
			}
			int accessType = -1;
			Condition value2 = conditionConfig.Value;
			if (string.IsNullOrEmpty(value2.Description))
			{
				continue;
			}
			value2 = conditionConfig.Value;
			if (value2.AccessId != 0)
			{
				GetWayConfig instance2 = GetWayConfig.Instance;
				value2 = conditionConfig.Value;
				Nullable configById = instance2.GetConfigById(value2.AccessId);
				int num;
				if (!configById.HasValue)
				{
					num = -1;
				}
				else
				{
					AccessPath valueOrDefault = configById.GetValueOrDefault();
					num = valueOrDefault.SkipName;
				}
				accessType = num;
			}
			ActivityConditionData activityConditionData = new ActivityConditionData
			{
				ConditionId = conditionId
			};
			value2 = conditionConfig.Value;
			activityConditionData.ConditionTextId = value2.Description;
			activityConditionData.IsFinished = false;
			value2 = conditionConfig.Value;
			activityConditionData.AccessId = value2.AccessId;
			activityConditionData.AccessType = accessType;
			ActivityConditionData item = activityConditionData;
			list.Add(item);
		}
		value = config.Value;
		ConditionGroupData param = new ConditionGroupData(value.OpenConditionId, list);
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, param);
	}
}
