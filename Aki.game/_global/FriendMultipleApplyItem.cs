using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FriendMultipleApplyItem : GridProxyAbstract<FriendApplyData>
{
	private class EFriendMultipleApplyItem
	{
		public const int PlayerName = 0;

		public const int RoleHead = 1;

		public const int Level = 2;

		public const int CountDownProgressBar = 3;

		public const int AgreeBtn = 4;

		public const int RefuseBtn = 5;
	}

	private FriendApplyData? ApplyData;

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

	public override void Refresh(FriendApplyData data, bool isSelected, int gridIndex)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		ApplyData = data;
		FriendData applyPlayerData = data.ApplyPlayerData;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(applyPlayerData.PlayerHeadPhoto);
		object obj;
		if (!roleConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			obj = valueOrDefault.Card;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			SetTextureByPath(text, GetTexture(1));
		}
		GetText(0).SetText(applyPlayerData.PlayerName, true);
		GetText(2).SetText(applyPlayerData.PlayerLevel.ToString(), true);
	}

	public void UpdateCountDownProgressBar()
	{
		if (ApplyData != null)
		{
			CountDownBar.SetFillAmount((float)(ApplyData.ApplyTimeLeftTime / (double)FriendModel.Instance.ApplyCdTime));
			if (ApplyData.ApplyTimeLeftTime <= 0.0)
			{
				EventSystem.Instance.Emit(EEventName.FriendOnMultiItemAction, ApplyData.ApplyPlayerData.PlayerId);
			}
		}
	}

	private void OnClickAgreeBtn()
	{
		FriendController.Instance.RequestFriendApplyHandle(new List<int> { ApplyData.ApplyPlayerData.PlayerId }, (FriendApplyOperator)0);
		if (ApplyData != null)
		{
			EventSystem.Instance.Emit(EEventName.FriendOnMultiItemAction, ApplyData.ApplyPlayerData.PlayerId);
		}
	}

	private void OnClickRefuseBtn()
	{
		FriendController.Instance.RequestFriendApplyHandle(new List<int> { ApplyData.ApplyPlayerData.PlayerId }, (FriendApplyOperator)1);
		if (ApplyData != null)
		{
			EventSystem.Instance.Emit(EEventName.FriendOnMultiItemAction, ApplyData.ApplyPlayerData.PlayerId);
		}
	}
}
