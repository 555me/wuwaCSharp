using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public class MultiMotorSettlementPlayerChampionItem : MultiMotorSettlementPlayerItem
{
	private class EChampionComponents
	{
		public const int RoleTexture = 0;

		public const int TagText = 1;

		public const int Tag2Text = 2;

		public const int TimeText = 3;

		public const int OnlineNumberSprite = 4;

		public const int PlayerNameText = 5;

		public const int AddFriendBtn = 6;

		public const int HaveApplyItem = 7;

		public const int TagTextItem = 8;

		public const int ChampionCountText = 9;
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickAddFriendBtn));
		BtnBindInfo = list2;
	}

	protected override void RefreshTime(int time, bool isFinish)
	{
		if (time <= 0 || !isFinish)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "MultiMotorNotFinished");
			return;
		}
		string remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat5((double)time * TimeUtil.Instance.Millisecond);
		GetText(3).SetText(remainTimeDataFormat, true);
	}

	protected override void RefreshRoleTexture(int skinId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorOnlineRoleSkinBySkinId = MultiMotorConfig.Instance.GetMotorOnlineRoleSkinBySkinId(skinId);
		if (motorOnlineRoleSkinBySkinId.HasValue)
		{
			MotorOnlineRoleSkin value = motorOnlineRoleSkinBySkinId.Value;
			SetTextureByPath(value.RoleStand, GetTexture(0));
		}
	}

	protected override void RefreshChampionInfo(OnlineMotorSettleInfo data)
	{
		RefreshChampionCount(data.ChampionExtra.FirstCount);
	}

	private void RefreshChampionCount(int count)
	{
		GetText(9).SetText(count.ToString(), true);
	}
}
