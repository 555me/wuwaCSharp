using UnrealEngine;

public class IkTarget
{
	public Vector Location = Vector.Create();

	public Quat Rotation = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public double Alpha;

	private readonly FIKTarget CacheUeIkTarget = new FIKTarget();

	public IkTarget(Vector? location = null, Quat? rotation = null, double? alpha = null)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		Location = location ?? Vector.Create(0.0, 0.0, 0.0);
		Rotation = rotation ?? Quat.Create(0.0, 0.0, 0.0, 1.0);
		Alpha = alpha.GetValueOrDefault();
	}

	public bool Equals(IkTarget? inB)
	{
		if (inB != null)
		{
			if (Location.Equals(inB.Location, 9.999999747378752E-05) && Rotation.Equals(inB.Rotation, 0.0001f))
			{
				return Alpha == inB.Alpha;
			}
			return false;
		}
		return Alpha == 0.0;
	}

	public void DeepCopy(IkTarget? other)
	{
		if (other != null)
		{
			Location.DeepCopy(other.Location);
			Rotation.DeepCopy(other.Rotation);
			Alpha = other.Alpha;
		}
		else
		{
			Alpha = 0.0;
		}
	}

	public FIKTarget ToUeIkTarget()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		FIKTarget cacheUeIkTarget = CacheUeIkTarget;
		cacheUeIkTarget.Location = Location.ToUeVectorOld();
		cacheUeIkTarget.Rotation = Rotation.ToUeQuat();
		cacheUeIkTarget.Alpha = (float)Alpha;
		return cacheUeIkTarget;
	}
}
