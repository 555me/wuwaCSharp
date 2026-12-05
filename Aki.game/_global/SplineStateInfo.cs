public class SplineStateInfo
{
	public int PbDataId;

	public Vector Location = Vector.Create();

	public bool InRange;

	public SplineStateInfo(int id, Vector loc)
	{
		PbDataId = id;
		Location = loc;
	}
}
