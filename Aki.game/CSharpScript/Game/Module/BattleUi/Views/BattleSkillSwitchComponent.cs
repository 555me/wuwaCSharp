using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillSwitchComponent : UiPanelBase
{
	private enum ESkillNumItem
	{
		ArrowSprite,
		PanelNum,
		TextNum,
		ItemTimesRoot,
		TxtTimes
	}

	[StaticVariableRuleIgnore]
	private static readonly int[] RotatorAngles = new int[8] { 135, 90, 45, 0, -45, -90, -135, -180 };

	private const int ITEM_ANGLE_INDEX = 7;

	private int? SwitchIndex;

	private readonly Dictionary<string, Action> OperationMap = new Dictionary<string, Action>();

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		foreach (Action value in OperationMap.Values)
		{
			value();
		}
		EventSystem.Instance.Add(EEventName.OnChangeSelectedExploreId, (Action)RefreshSwitch);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeSelectedExploreId, (Action)RefreshSwitch);
		OperationMap.Clear();
	}

	public void SetComponentActive(bool visibility)
	{
		if (InAsyncLoading())
		{
			OperationMap["SetActive"] = Callback;
		}
		else
		{
			Callback();
		}
		void Callback()
		{
			SetActive(visibility);
		}
	}

	public void RefreshSwitch()
	{
		if (InAsyncLoading())
		{
			OperationMap["RefreshComponent"] = Callback;
		}
		else
		{
			Callback();
		}
		void Callback()
		{
			int currentExploreSkillId = RouletteModel.Instance.CurrentExploreSkillId;
			int index = RouletteModel.Instance.GetCurrentExploreRouletteListData().GetRouletteIdList().IndexOf(currentExploreSkillId);
			if (currentExploreSkillId == 3002 || currentExploreSkillId == 3001)
			{
				UpdateSwitch(7);
			}
			else
			{
				UpdateSwitch(index);
			}
		}
	}

	public void UpdateSwitch(int index)
	{
		if (SwitchIndex != index && index < RotatorAngles.Length)
		{
			if (InAsyncLoading())
			{
				OperationMap["UpdateSwitch"] = Callback;
			}
			else
			{
				Callback();
			}
		}
		void Callback()
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			SwitchIndex = index;
			UUISprite sprite = GetSprite(0);
			((UUIItem)sprite).SetUIActive(index >= 0);
			if (index >= 0)
			{
				FRotator val = new FRotator
				{
					Yaw = RotatorAngles[index]
				};
				((UUIItem)sprite).SetUIRelativeRotation(ref val);
			}
		}
	}

	public void UpdateNumPanel(bool bVisible, int? num = null)
	{
		if (InAsyncLoading())
		{
			OperationMap["UpdateNumPanel"] = Callback;
		}
		else
		{
			Callback();
		}
		void Callback()
		{
			GetItem(1).SetUIActive(bVisible);
			if (bVisible && num.HasValue)
			{
				GetText(2).SetText(num.Value.ToString(), true);
			}
		}
	}

	public void UpdatePointPanel(bool bVisible, int? totalNum = null, int? setNum = null)
	{
		if (InAsyncLoading())
		{
			OperationMap["UpdatePointPanel"] = Callback;
		}
		else
		{
			Callback();
		}
		void Callback()
		{
			GetItem(3).SetUIActive(bVisible);
			if (bVisible && totalNum.HasValue && setNum.HasValue && !(totalNum < setNum))
			{
				string text = $"{setNum}/{totalNum}";
				UUIText? text2 = GetText(4);
				if (text2 != null)
				{
					text2.SetText(text, true);
				}
			}
		}
	}
}
