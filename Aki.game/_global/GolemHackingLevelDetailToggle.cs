using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GolemHackingLevelDetailToggle : UiPanelBase
{
	public Action<int, bool>? OnClickedCallback;

	protected bool IsHard;

	public int LevelId;

	public GolemHackingLevelDetailToggle(int levelId)
	{
		LevelId = levelId;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
		if (extendToggle2 != null)
		{
			((FMulticastScriptDelegate)extendToggle2.OnStateChange).Clear();
		}
	}

	public void SetSelected(bool selected)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(selected ? 1 : 0), true, false, false);
		}
	}

	public void SetFocusGamepad()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		UUIItem toggle = ((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get();
		if (Info.Instance.IsInGamepad())
		{
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(toggle, checkDirty: true);
			}), (Stat)null, (string)null);
		}
	}

	public virtual bool RefreshState(bool needAnim = false)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		GolemHackingActivityData activityData = GolemHackingController.Instance.GetActivityData();
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(activityData.CheckLevelRedDot(LevelId));
		}
		bool flag = (int)activityData.GetLevelInfo(LevelId).State == 2;
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		return flag;
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickedCallback?.Invoke(LevelId, IsHard);
		}
	}
}
