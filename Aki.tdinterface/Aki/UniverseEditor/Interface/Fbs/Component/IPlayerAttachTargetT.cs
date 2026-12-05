namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPlayerAttachTargetT
{
	public EAttachType Type { get; set; }

	public IPlayerAttachTargetT()
	{
		Type = EAttachType.Actor;
	}
}
