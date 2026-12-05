using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiSlideControlData
{
	private bool Visible;

	public readonly Vector2D Position = Vector2D.Create(0.0, 0.0);

	private UUIItem? CurItem;

	private readonly Vector2D TouchBeginPos = Vector2D.Create(0.0, 0.0);

	public Vector2D TouchMoveDir = Vector2D.Create(0.0, 0.0);

	public int TouchId = -1;

	public void OnPress(UUIItem item, float x, float y)
	{
		CurItem = item;
		Position.Set((double)x, (double)y);
		SetVisible(visible: true);
		TouchBeginPos.Set(0.0, 0.0);
		TouchMoveDir.Set(0.0, 0.0);
	}

	public void OnRelease(UUIItem item)
	{
		if (CurItem == item)
		{
			CurItem = null;
			SetVisible(visible: false);
			TouchBeginPos.Set(0.0, 0.0);
			TouchMoveDir.Set(0.0, 0.0);
		}
	}

	public void OnTouch(InputDistributeDefine.ITouchData touchData)
	{
		if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchBegin)
		{
			TouchBeginPos.Set(touchData.TouchPosition.X, touchData.TouchPosition.Y);
			TouchMoveDir.Set(0.0, 0.0);
			TouchId = touchData.TouchId;
		}
		else if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchMove)
		{
			TouchMoveDir.Set(touchData.TouchPosition.X - TouchBeginPos.X, touchData.TouchPosition.Y - TouchBeginPos.Y);
		}
	}

	public void Preload()
	{
	}

	public void ForceStop()
	{
		SetVisible(visible: false);
		CurItem = null;
	}

	public bool GetVisible()
	{
		return Visible;
	}

	public void SetVisible(bool visible)
	{
		Visible = visible;
		EventSystem.Instance.Emit(EEventName.BattleUiSlideControlVisibleChanged, visible);
	}
}
