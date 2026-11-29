public class DamageViewOffsetInfo
{
	public double LastUpdateTime;

	public float OffsetX;

	public float OffsetY;

	public int Index;

	public int DamageTextAreaId;

	public float DistanceScale;

	public void Reset()
	{
		LastUpdateTime = 0.0;
		OffsetX = 0f;
		OffsetY = 0f;
		Index = 0;
		DamageTextAreaId = 0;
		DistanceScale = 0f;
	}
}
