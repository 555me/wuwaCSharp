namespace Aki.Game.LevelGamePlay.SceneInteract.Point.Context;

public class RangeGateBinding
{
	public readonly int DisableRangeId;

	public readonly int EnableRangeId;

	private bool Disposed;

	public RangeGateBinding(int EnableRangeId, int DisableRangeId)
	{
		this.EnableRangeId = EnableRangeId;
		this.DisableRangeId = DisableRangeId;
		InteractBoxQueryManager.Instance.AddRef(EnableRangeId);
		InteractBoxQueryManager.Instance.AddRef(DisableRangeId);
	}

	public void Dispose()
	{
		if (!Disposed)
		{
			Disposed = true;
			InteractBoxQueryManager.Instance.Release(EnableRangeId);
			InteractBoxQueryManager.Instance.Release(DisableRangeId);
		}
	}
}
