namespace CSharpScript.Game.Module.AutoAttach;

public interface IAutoAttachBaseView<T>
{
	int GetDataLength();

	int GetShowItemNum();

	float GetItemSize();

	float GetGap();

	bool GetIfCircle();

	float GetViewSize();

	EAttachDirection? GetCurrentMoveDirection();

	float GetTrueBoundary();

	int GetCurrentSelectIndex();
}
