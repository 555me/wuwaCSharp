namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAdsorbComponentT
{
	public bool Disabled { get; set; }

	public float Range { get; set; }

	public float StartVelocity { get; set; }

	public float Acceleration { get; set; }

	public IEntityStateT ActiveStateCondition { get; set; }

	public int AdsorbLimitedTime { get; set; }

	public byte NullMask { get; set; }

	public IAdsorbComponentT()
	{
		Disabled = false;
		Range = 0f;
		StartVelocity = 0f;
		Acceleration = 0f;
		ActiveStateCondition = null;
		AdsorbLimitedTime = 0;
		NullMask = 0;
	}
}
