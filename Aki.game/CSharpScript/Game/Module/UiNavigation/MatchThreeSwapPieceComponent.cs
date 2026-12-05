using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class MatchThreeSwapPieceComponent : HotKeyComponent
{
	private const float AXIS_TRIGGER_THRESHOLD = 0.6f;

	private const float AXIS_RELEASE_THRESHOLD = 0.2f;

	private bool AxisConsumed;

	public MatchThreeSwapPieceComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInit()
	{
		string axisName = GetAxisName();
		if (StringUtils.IsEmpty(axisName))
		{
			AxisConsumed = false;
			return;
		}
		float axisValue = InputDistributeModel.Instance.GetAxisValue(axisName);
		AxisConsumed = Math.Abs(axisValue) > 0.2f;
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		float num = Math.Abs(value);
		if (num <= 0.2f)
		{
			AxisConsumed = false;
		}
		else
		{
			if (AxisConsumed || num < 0.6f)
			{
				return;
			}
			ELGUINavigationDirection p;
			if (axisName == "UiScroll1")
			{
				p = ((!(value > 0f)) ? ((ELGUINavigationDirection)3) : ((ELGUINavigationDirection)4));
			}
			else
			{
				if (!(axisName == "UiScroll2"))
				{
					return;
				}
				p = ((!(value > 0f)) ? ((ELGUINavigationDirection)1) : ((ELGUINavigationDirection)2));
			}
			AxisConsumed = true;
			EventSystem.Instance.Emit<ELGUINavigationDirection>(EEventName.MatchThreeSwapPieceInput, p);
		}
	}

	protected override void OnClear()
	{
		AxisConsumed = false;
	}

	protected override void OnFinishInputAxis(string axisName)
	{
		AxisConsumed = false;
	}
}
