public class CachedSafetyLocationRecorder : ISafetyLocationGetter, IClear
{
	public readonly Vector SafetyLocation = Vector.Create();

	public bool IsSafety;

	public Vector? GetSafetyLocation()
	{
		if (!IsSafety)
		{
			return null;
		}
		return SafetyLocation;
	}

	public bool ClearObject()
	{
		IsSafety = false;
		return true;
	}
}
