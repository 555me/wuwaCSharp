using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRoleBlessingTips : UiViewBase
{
	private class EComponents
	{
		public const int PanelSelf = 0;

		public const int TexHeadIcon = 1;

		public const int TxtName = 2;

		public const int TxtInfo = 3;
	}

	private TimerHandle? CloseTimer;

	public RoverlikeRoleBlessingTips(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		if (OpenParam is RoverlikeGainEntry entry)
		{
			RefreshTips(entry);
		}
	}

	protected override void OnFinishShow()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		RoverlikeActivityController instance = RoverlikeActivityController.Instance;
		int? num;
		if (instance == null)
		{
			num = null;
		}
		else
		{
			RoverlikeActivityData? currentActivityData = instance.GetCurrentActivityData();
			if (currentActivityData == null)
			{
				num = null;
			}
			else
			{
				RoverRogueActivity value = currentActivityData.GetParamConfig().Value;
				num = value.BlessRoleInfoShowTime;
			}
		}
		int? num2 = num;
		int valueOrDefault = num2.GetValueOrDefault();
		if (valueOrDefault <= 0)
		{
			CloseMe();
			return;
		}
		ClearCloseTimer();
		CloseTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			CloseTimer = null;
			CloseMe();
		}), (float)valueOrDefault, (Stat)null, (string)null, true, 1f);
	}

	protected override void OnBeforeDestroy()
	{
		ClearCloseTimer();
	}

	private void RefreshTips(RoverlikeGainEntry entry)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(entry.ConfigId);
		if (blessConfig.HasValue)
		{
			RoverlikeConfig instance = RoverlikeConfig.Instance;
			RoverRogueBless value = blessConfig.Value;
			Nullable blessRoleConfig = instance.GetBlessRoleConfig(value.BlessRoleId);
			if (blessRoleConfig.HasValue)
			{
				RoverRogueBlessRole value2 = blessRoleConfig.Value;
				SetTextureShowUntilLoaded(value2.RoleIcon, GetTexture(1));
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text = GetText(2);
				value2 = blessRoleConfig.Value;
				instance2.SetLocalTextNew(text, value2.BlessRoleName);
			}
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text2 = GetText(3);
			value = blessConfig.Value;
			instance3.SetLocalTextNew(text2, value.TriggerRoleInfo);
		}
	}

	private void ClearCloseTimer()
	{
		if (CloseTimer != null && TimerSystem.Instance.Has(CloseTimer))
		{
			TimerSystem.Instance.Remove(CloseTimer);
		}
		CloseTimer = null;
	}
}
