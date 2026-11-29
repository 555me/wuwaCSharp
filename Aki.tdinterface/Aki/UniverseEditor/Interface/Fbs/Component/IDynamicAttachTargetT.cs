namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicAttachTargetT
{
	public EAttachType Type { get; set; }

	public IDynamicAttachTargetT()
	{
		Type = EAttachType.Actor;
	}
}
