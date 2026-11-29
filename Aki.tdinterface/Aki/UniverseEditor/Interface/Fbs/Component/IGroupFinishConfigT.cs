namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGroupFinishConfigT
{
	public EGroupFinishConfig Type { get; set; }

	public IGroupFinishConfigT()
	{
		Type = EGroupFinishConfig.Silence;
	}
}
