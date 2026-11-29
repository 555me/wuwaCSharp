namespace CSharpScript.Game.Render;

public class InterpolateFactor
{
	private EInterpolateRangeType TypeInternal;

	public float Factor;

	public EInterpolateRangeType Type
	{
		get
		{
			return TypeInternal;
		}
		set
		{
			if (TypeInternal != value)
			{
				TypeInternal = value;
			}
		}
	}
}
