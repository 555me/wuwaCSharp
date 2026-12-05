public class InterestItemPosition : InterestItemBase
{
	public Vector Position = Vector.Create();

	public override EInterestItemType Type => EInterestItemType.Position;

	public override bool GetLocation(Vector outVector)
	{
		outVector.DeepCopy(Position);
		return true;
	}

	public override string GetDebugInfo()
	{
		return $"X: {Position.X}, Y: {Position.Y}, Z: {Position.Z}";
	}
}
