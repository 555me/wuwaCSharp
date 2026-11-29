namespace Aki.Game.Module.Activity.ActivityContent.Tetris.Input;

internal abstract class TetrisNativeInputAdapter(ITetrisDragHost host) : ITetrisInputAdapter
{
	protected ITetrisDragHost Host { get; } = host;

	protected bool IsStarted { get; private set; }

	public abstract EInputControllerMainType InputMode { get; }

	public virtual void Start()
	{
		IsStarted = true;
	}

	public virtual void Stop()
	{
		IsStarted = false;
	}

	public virtual void OnTick(float delta)
	{
	}

	public virtual void OnDragCancelled()
	{
	}

	public virtual long OnBeginDrag(in TetrisPointerSnapshot pointer, BlockInstance? shape)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsStarted || pointer.InputMode != InputMode)
		{
			return 0L;
		}
		if (!Host.TryBeginDrag(in pointer, shape, out var sessionId))
		{
			return 0L;
		}
		return sessionId;
	}

	public virtual bool OnDrag(long sessionId, in TetrisPointerSnapshot pointer)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (IsStarted && pointer.InputMode == InputMode && Host.MatchesNativeDrag(sessionId, in pointer))
		{
			return Host.UpdateDrag(sessionId, pointer.PointerPosition);
		}
		return false;
	}

	public virtual bool OnEndDrag(long sessionId, in TetrisPointerSnapshot pointer)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsStarted || pointer.InputMode != InputMode || !Host.MatchesNativeDrag(sessionId, in pointer))
		{
			return false;
		}
		ETetrisDragCompleteResult eTetrisDragCompleteResult = Host.CompleteDrag(sessionId, pointer.PointerPosition);
		bool flag = ((eTetrisDragCompleteResult == ETetrisDragCompleteResult.Ignored || eTetrisDragCompleteResult == ETetrisDragCompleteResult.OutsideBoard) ? true : false);
		return !flag;
	}

	public virtual void OnPointerDown(in TetrisPointerSnapshot pointer, BlockInstance? shape)
	{
	}

	public virtual void OnPointerUp(in TetrisPointerSnapshot pointer)
	{
	}

	public virtual void OnPickShape(int handIndex)
	{
	}
}
