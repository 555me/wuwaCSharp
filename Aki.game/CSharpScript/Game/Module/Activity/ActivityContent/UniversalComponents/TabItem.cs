using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.UniversalComponents;

public class TabItem : GridProxyAbstract<IActivityTab>
{
	private Action<int>? TabFunction;

	private Action<int>? TabClickExtraFunction;

	private Func<bool, int, bool>? TabCanExecuteChangedFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		UUIExtendToggle toggle = GetExtendToggle(0);
		toggle.CanExecuteChange.Bind((Func<bool>)(() =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return CanTabToggleExecuteChange(toggle.ToggleState);
		}));
		GetItem(2).SetUIActive(false);
	}

	private bool CanTabToggleExecuteChange(EToggleState state)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (TabCanExecuteChangedFunction != null)
		{
			return TabCanExecuteChangedFunction((int)state == 1, GridIndex);
		}
		return true;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		TabFunction?.Invoke(GridIndex);
		TabClickExtraFunction?.Invoke(GridIndex);
	}

	public override void Refresh(IActivityTab data, bool isSelected, int gridIndex)
	{
		if (data.TabData.TabName != null && !StringUtils.IsEmpty(data.TabData.TabName))
		{
			GetText(1).SetText(data.TabData.TabName, true);
			SetActive(visibility: true);
		}
		else
		{
			SetActive(visibility: false);
		}
		bool uIActive = false;
		foreach (IActivityRewardData data2 in data.TabData.DataList)
		{
			if (data2.RewardState == EActivityRewardState.Enable)
			{
				uIActive = true;
				break;
			}
		}
		GetItem(2).SetUIActive(uIActive);
		if (data.TabData.TabExtraFunction != null)
		{
			TabClickExtraFunction = data.TabData.TabExtraFunction;
		}
		TabFunction = data.TabFunction;
		TabCanExecuteChangedFunction = data.TabCanExecuteFunction;
	}

	public void SetTabToggleState(bool state, bool? fireEvent = null)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(state ? 1 : 0), false, false, false);
		if (state && fireEvent == true)
		{
			OnClickToggle((EToggleState)(state ? 1 : 0));
		}
	}
}
