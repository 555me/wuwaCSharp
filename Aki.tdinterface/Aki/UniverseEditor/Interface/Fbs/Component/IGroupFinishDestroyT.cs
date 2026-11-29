namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGroupFinishDestroyT
{
	public EGroupFinishConfig Type { get; set; }

	public IEntityStateT SwitchSpecifiedStatus { get; set; }

	public IGroupFinishDestroyT()
	{
		Type = EGroupFinishConfig.Silence;
		SwitchSpecifiedStatus = null;
	}
}
