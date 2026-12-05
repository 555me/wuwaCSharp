namespace Aki.Game.Module.Activity.ActivityContent.Tetris.Input;

internal sealed class TetrisTouchInputAdapter : TetrisNativeInputAdapter
{
	public override EInputControllerMainType InputMode => (EInputControllerMainType)3;

	public TetrisTouchInputAdapter(ITetrisDragHost host, int viewId)
		: base(host)
	{
	}

	public override long OnBeginDrag(in TetrisPointerSnapshot pointer, BlockInstance? shape)
	{
		if (!IsPrimaryTouch(in pointer))
		{
			LogInput("RejectBegin", 0L, in pointer);
			return 0L;
		}
		long num = base.OnBeginDrag(in pointer, shape);
		if (num != 0L)
		{
			LogInput("Begin", num, in pointer);
		}
		return num;
	}

	public override bool OnDrag(long sessionId, in TetrisPointerSnapshot pointer)
	{
		if (IsPrimaryTouch(in pointer))
		{
			return base.OnDrag(sessionId, in pointer);
		}
		return false;
	}

	public override bool OnEndDrag(long sessionId, in TetrisPointerSnapshot pointer)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!IsStarted || !IsPrimaryTouch(in pointer) || !Host.MatchesNativeDrag(sessionId, in pointer))
		{
			return false;
		}
		ETetrisDragCompleteResult eTetrisDragCompleteResult = Host.CompleteDrag(sessionId, pointer.PointerPosition);
		LogInput("Complete", sessionId, in pointer, eTetrisDragCompleteResult);
		bool flag = ((eTetrisDragCompleteResult == ETetrisDragCompleteResult.Ignored || eTetrisDragCompleteResult == ETetrisDragCompleteResult.OutsideBoard) ? true : false);
		return !flag;
	}

	private bool IsPrimaryTouch(in TetrisPointerSnapshot pointer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (pointer.InputMode == InputMode)
		{
			return pointer.PointerId == 0;
		}
		return false;
	}

	private void LogInput(string phase, long sessionId, in TetrisPointerSnapshot pointer, ETetrisDragCompleteResult? result = null)
	{
	}
}
