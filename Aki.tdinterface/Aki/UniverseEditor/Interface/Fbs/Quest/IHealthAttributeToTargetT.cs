namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IHealthAttributeToTargetT
{
	public EAttributeToTarget Type { get; set; }

	public float Min { get; set; }

	public float Max { get; set; }

	public bool ZeroHealthOnDeath { get; set; }

	public byte NullMask { get; set; }

	public IHealthAttributeToTargetT()
	{
		Type = EAttributeToTarget.Health;
		Min = 0f;
		Max = 0f;
		ZeroHealthOnDeath = false;
		NullMask = 0;
	}
}
