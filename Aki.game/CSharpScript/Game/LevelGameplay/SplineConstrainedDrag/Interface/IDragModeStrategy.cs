using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Define;

namespace CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;

public interface IDragModeStrategy
{
	EKuroSplineConstrainedDragMode Mode { get; }

	void OnActivate(IKuroSplineConstrainedDrag host);

	void OnDeactivate();

	void BeginDrag();

	void SetCurrentScreenPosition(Vector screenPosition);

	void ApplyScreenDelta(Vector screenDelta);

	void EndDrag();
}
