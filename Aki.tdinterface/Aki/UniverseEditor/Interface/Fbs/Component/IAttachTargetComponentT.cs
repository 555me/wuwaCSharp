namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAttachTargetComponentT
{
	public bool Disabled { get; set; }

	public TAttachTargetUnion AttachTarget { get; set; }

	public EAttachRuleType PosRule { get; set; }

	public EAttachRuleType RotRule { get; set; }

	public TAttachTimingUnion AttachTiming { get; set; }

	public byte NullMask { get; set; }

	public IAttachTargetComponentT()
	{
		Disabled = false;
		AttachTarget = null;
		PosRule = EAttachRuleType.Relatively;
		RotRule = EAttachRuleType.Relatively;
		AttachTiming = null;
		NullMask = 0;
	}
}
