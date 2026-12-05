using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonStartButtonItem : UiPanelBase
{
	private enum EChildType
	{
		BtnMultiple,
		BtnSolo,
		BtnTeam
	}

	private double NextCanClickButtonTime;

	public Action? OnClickBtnSoloCallBack;

	public Action? OnClickBtnMultipleCallBack;

	public Action? OnClickBtnTeamCallBack;

	private const int CLICK_INSTANCE_BEGIN_BUTTON_CD = 500;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickBtnSolo));
		num++;
		span2[num] = (0, new Action(OnClickBtnMultiple));
		num++;
		span2[num] = (2, new Action(OnClickBtnTeam));
		BtnBindInfo = list2;
	}

	public void RefreshItem(InstOnlineType instanceOnlineType)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		SetActive(visibility: true);
		if (GameModeModel.Instance.IsMulti && !OnlineModel.Instance.GetIsMyTeam())
		{
			SetButtonUiActive(0, value: false);
			SetButtonUiActive(1, value: false);
			SetButtonUiActive(2, value: false);
			return;
		}
		if ((int)instanceOnlineType == 1)
		{
			SetButtonUiActive(0, value: false);
			SetButtonUiActive(1, value: true);
			SetButtonUiActive(2, value: false);
			return;
		}
		if ((int)instanceOnlineType == 2)
		{
			SetButtonUiActive(0, value: true);
			SetButtonUiActive(1, value: false);
			if (GameModeModel.Instance.IsMulti)
			{
				SetButtonUiActive(2, value: true);
			}
			else
			{
				SetButtonUiActive(2, value: false);
			}
			return;
		}
		SetButtonUiActive(0, value: true);
		if (!GameModeModel.Instance.IsMulti)
		{
			SetButtonUiActive(1, value: true);
			SetButtonUiActive(2, value: false);
		}
		else
		{
			SetButtonUiActive(1, value: false);
			SetButtonUiActive(2, value: true);
		}
	}

	public void OnClickBtnSolo()
	{
		if (GetIsAllowedClickBegin())
		{
			NextCanClickButtonTime = TimeUtil.Instance.GetServerTimeStamp() + 500.0;
			OnClickBtnSoloCallBack?.Invoke();
		}
	}

	private void OnClickBtnMultiple()
	{
		if (GetIsAllowedClickBegin())
		{
			NextCanClickButtonTime = TimeUtil.Instance.GetServerTimeStamp() + 500.0;
			OnClickBtnMultipleCallBack?.Invoke();
		}
	}

	private void OnClickBtnTeam()
	{
		if (GetIsAllowedClickBegin())
		{
			NextCanClickButtonTime = TimeUtil.Instance.GetServerTimeStamp() + 500.0;
			OnClickBtnTeamCallBack?.Invoke();
		}
	}

	private bool GetIsAllowedClickBegin()
	{
		if (NextCanClickButtonTime > TimeUtil.Instance.GetServerTimeStamp())
		{
			return false;
		}
		return true;
	}
}
