using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class InteractWheelComponent : HotKeyComponent
{
	private const int ZOOM_THRESHOLD = 1;

	private int TotalNumInternal;

	private int IndexInternal;

	private float ZoomValue;

	protected new bool IsPress;

	private readonly bool AllowLoop;

	public InteractWheelComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		float num = 0f - value;
		if (ZoomValue * num < 0f)
		{
			ZoomValue = 0f;
		}
		ZoomValue += num;
		float num2 = (float)((num > 0f) ? 1 : (-1)) * (float)Math.Floor(Math.Abs(ZoomValue / 1f));
		ZoomValue -= 1f * num2;
		bool flag = value != 0f;
		if (IsPress != flag)
		{
			IsPress = flag;
			if (value > 0f)
			{
				UiNavigationNewController.Instance.FindTarget((ELGUINavigationDirection)6);
			}
			else if (value < 0f)
			{
				UiNavigationNewController.Instance.FindTarget((ELGUINavigationDirection)5);
			}
		}
	}

	protected override void OnRefreshMode()
	{
		CurComponent.SetNeedRefreshKeyName(value: false);
		base.OnRefreshMode();
	}

	public bool UpdateIndex(int totalNum)
	{
		int indexInternal = IndexInternal;
		UpdateIndexInternal(totalNum);
		return IndexInternal != indexInternal;
	}

	private void UpdateIndexInternal(int totalNum)
	{
		if (totalNum != 0)
		{
			TotalNumInternal = totalNum;
		}
		if (TotalNumInternal == 0 || (IndexInternal >= 0 && IndexInternal < TotalNumInternal))
		{
			return;
		}
		if (!AllowLoop)
		{
			IndexInternal = Math.Max(0, Math.Min(IndexInternal, TotalNumInternal - 1));
			return;
		}
		IndexInternal %= TotalNumInternal;
		if (IndexInternal < 0)
		{
			IndexInternal = TotalNumInternal + IndexInternal;
		}
	}
}
