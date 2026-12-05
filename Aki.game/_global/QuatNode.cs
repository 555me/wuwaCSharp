public class QuatNode
{
	public Quat Quaternion;

	public double CostBase;

	public double Cost;

	public Vector VectorCache;

	public QuatNode(Quat quat, double cost)
	{
		Quaternion = Quat.Create(quat);
		CostBase = cost;
		Cost = 0.0;
		VectorCache = Vector.Create();
	}
}
