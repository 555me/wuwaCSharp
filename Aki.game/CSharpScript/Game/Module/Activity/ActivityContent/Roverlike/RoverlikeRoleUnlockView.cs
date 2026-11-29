using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRoleUnlockView : UiViewBase
{
	private class EComponents
	{
		public const int SprClose = 0;

		public const int PnlRole = 1;

		public const int TexRole = 2;

		public const int TxtName1 = 3;

		public const int TxtName2 = 4;
	}

	private Action? OnClosed;

	private RoverlikeRoleUnlockViewParam? Param => OpenParam as RoverlikeRoleUnlockViewParam;

	public RoverlikeRoleUnlockView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnCloseClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		OnClosed = Param?.OnClosed;
		RefreshByBlessRole(Param?.BlessRoleId ?? 0);
	}

	protected override void OnBeforeDestroy()
	{
		Action? onClosed = OnClosed;
		OnClosed = null;
		onClosed?.Invoke();
	}

	private void RefreshByBlessRole(int blessRoleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Nullable blessRoleConfig = RoverlikeConfig.Instance.GetBlessRoleConfig(blessRoleId);
		if (blessRoleConfig.HasValue)
		{
			RoverRogueBlessRole value = blessRoleConfig.Value;
			SetTextureShowUntilLoaded(value.UnlockStand, GetTexture(2));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			value = blessRoleConfig.Value;
			instance.SetLocalTextNew(text, value.BlessRoleName);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(4);
			value = blessRoleConfig.Value;
			instance2.SetLocalTextNew(text2, value.SkillDesc);
		}
	}

	private void OnCloseClick()
	{
		CloseMe();
	}
}
