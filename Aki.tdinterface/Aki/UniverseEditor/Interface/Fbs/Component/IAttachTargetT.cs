namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAttachTargetT
{
	public EAttachType Type { get; set; }

	public IAttachTargetT()
	{
		Type = EAttachType.Actor;
	}
}
