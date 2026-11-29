using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Define;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;

namespace CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag;

public abstract class BaseDragModeStrategy : IDragModeStrategy
{
	protected IKuroSplineConstrainedDrag? Host;

	public abstract EKuroSplineConstrainedDragMode Mode { get; }

	public virtual void OnActivate(IKuroSplineConstrainedDrag host)
	{
		Host = host;
	}

	public virtual void OnDeactivate()
	{
	}

	public virtual void BeginDrag()
	{
		Host?.RunCommonBeginDrag();
	}

	public virtual void EndDrag()
	{
	}

	public abstract void SetCurrentScreenPosition(Vector screenPosition);

	public abstract void ApplyScreenDelta(Vector screenDelta);
}
