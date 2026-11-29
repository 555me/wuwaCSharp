namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGroupFinishSilenceT
{
	public EGroupFinishConfig Type { get; set; }

	public IEntityStateT SwitchSpecifiedStatus { get; set; }

	public IGroupFinishSilenceT()
	{
		Type = EGroupFinishConfig.Silence;
		SwitchSpecifiedStatus = null;
	}
}
