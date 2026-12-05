namespace Aki.Game.Module.Activity.ActivityContent.Tetris.Input;

internal interface ITetrisInputAdapter
{
	EInputControllerMainType InputMode { get; }

	void Start();

	void Stop();

	void OnTick(float delta);

	void OnDragCancelled();

	long OnBeginDrag(in TetrisPointerSnapshot pointer, BlockInstance? shape);

	bool OnDrag(long sessionId, in TetrisPointerSnapshot pointer);

	bool OnEndDrag(long sessionId, in TetrisPointerSnapshot pointer);

	void OnPointerDown(in TetrisPointerSnapshot pointer, BlockInstance? shape);

	void OnPointerUp(in TetrisPointerSnapshot pointer);

	void OnPickShape(int handIndex);
}
