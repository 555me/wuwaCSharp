using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class OnlineMultipleApplyItem : GridProxyAbstract<OnlineApplyData>
{
	private enum EOnlineMultipleApplyItem
	{
		PlayerName,
		RoleHead,
		Level,
		CountDownProgressBar,
		AgreeBtn,
		RefuseBtn
	}

	private OnlineApplyData? OnlineApplyData;

	private UUISprite? CountDownBar;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickAgreeBtn));
		num++;
		span2[num] = (5, new Action(OnClickRefuseBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		CountDownBar = GetSprite(3);
	}

	public override void Refresh(OnlineApplyData data, bool isSelected, int gridIndex)
	{
		OnlineApplyData = data;
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(data.HeadId, needLog: false);
		if (playerHeadData != null)
		{
			SetTextureByPath(playerHeadData.GetRoleHeadIconCircle(), GetTexture(1));
		}
		GetText(0).SetText(data.Name, true);
		GetText(2).SetText(data.Level.ToString(), true);
	}

	public void UpdateCountDownProgressBar()
	{
		if (OnlineApplyData != null)
		{
			CountDownBar.SetFillAmount((float)OnlineApplyData.ApplyTimeLeftTime / (float)OnlineModel.Instance.ApplyCd);
			if (OnlineApplyData.ApplyTimeLeftTime <= 0.0 && OnlineModel.Instance.GetCurrentApplyListById(OnlineApplyData.PlayerId) != null)
			{
				OnlineModel.Instance.DeleteCurrentApplyListById(OnlineApplyData.PlayerId);
				EventSystem.Instance.Emit(EEventName.OnRefreshApply);
			}
		}
	}

	private void OnClickAgreeBtn()
	{
		OnlineController.Instance.AgreeJoinResultRequest(OnlineApplyData.PlayerId, result: true);
	}

	private void OnClickRefuseBtn()
	{
		OnlineController.Instance.AgreeJoinResultRequest(OnlineApplyData.PlayerId, result: false);
		if (OnlineModel.Instance.GetCurrentApplyListById(OnlineApplyData.PlayerId) != null)
		{
			OnlineModel.Instance.DeleteCurrentApplyListById(OnlineApplyData.PlayerId);
			EventSystem.Instance.Emit(EEventName.OnRefreshApply);
		}
	}
}
