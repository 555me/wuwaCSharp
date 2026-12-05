using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlOutBackpackTouchInput
{
	private const double MultiTouchCoolDownSeconds = 0.5;

	private DangoBrawlOutBackpackItemBase? FirstItem;

	private int FirstPointerId;

	private bool InMultiTouch;

	private double MultiTouchEndTime = double.NegativeInfinity;

	public void OnPointerDown(DangoBrawlOutBackpackItemBase item, ULGUIPointerEventData? data)
	{
		if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
		{
			EnterMultiTouch();
			return;
		}
		if (InMultiTouch)
		{
			InMultiTouch = false;
		}
		FirstItem = item;
		FirstPointerId = ((data != null) ? data.pointerID : 0);
	}

	public bool TryAcceptPointerUp(DangoBrawlOutBackpackItemBase item, ULGUIPointerEventData? data)
	{
		int num = ((data != null) ? data.pointerID : 0);
		int touchFingerCount = TouchFingerManager.Instance.GetTouchFingerCount();
		double nowSeconds = Time.Instance.NowSeconds;
		if (touchFingerCount > 0)
		{
			EnterMultiTouch();
		}
		if (InMultiTouch)
		{
			if (touchFingerCount == 0)
			{
				InMultiTouch = false;
				MultiTouchEndTime = nowSeconds;
			}
			return false;
		}
		if (nowSeconds - MultiTouchEndTime < 0.5)
		{
			FirstItem = null;
			return false;
		}
		if (FirstItem == null || item != FirstItem || num != FirstPointerId)
		{
			return false;
		}
		FirstItem = null;
		return true;
	}

	public void Reset()
	{
		FirstItem = null;
		FirstPointerId = 0;
		InMultiTouch = false;
		MultiTouchEndTime = double.NegativeInfinity;
	}

	private void EnterMultiTouch()
	{
		InMultiTouch = true;
		FirstItem = null;
	}
}
