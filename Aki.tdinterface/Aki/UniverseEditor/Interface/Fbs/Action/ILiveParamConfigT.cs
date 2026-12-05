namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveParamConfigT
{
	public ELiveParamType Type { get; set; }

	public ILiveParamConfigT()
	{
		Type = ELiveParamType.Heat;
	}
}
