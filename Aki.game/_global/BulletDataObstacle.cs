using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletDataObstacle
{
	private readonly SReBulletDataObstacles Data;

	private Vector? CenterInternal;

	private float? RadiusInternal;

	public Vector Center
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (CenterInternal == null)
			{
				CenterInternal = Vector.Create((IVector)(object)Data.检测位置);
			}
			return CenterInternal;
		}
	}

	public float Radius
	{
		get
		{
			if (!RadiusInternal.HasValue)
			{
				RadiusInternal = Data.检测距离;
			}
			return RadiusInternal.Value;
		}
	}

	public BulletDataObstacle(SReBulletDataObstacles data)
	{
		Data = data;
	}

	public bool Preload()
	{
		_ = Center;
		_ = Radius;
		return true;
	}
}
