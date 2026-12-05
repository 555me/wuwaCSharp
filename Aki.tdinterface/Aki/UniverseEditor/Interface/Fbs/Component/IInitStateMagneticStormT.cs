namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInitStateMagneticStormT
{
	public EInitStateType Type { get; set; }

	public IInitStateMagneticStormT()
	{
		Type = EInitStateType.Birth;
	}
}
