namespace CSharpScript.Game.LevelGamePlay.SceneInteract.Point.Context;

public class RangeGateBinding
{
	private bool Disposed;

	public readonly int EnableRangeId;

	public readonly int DisableRangeId;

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
