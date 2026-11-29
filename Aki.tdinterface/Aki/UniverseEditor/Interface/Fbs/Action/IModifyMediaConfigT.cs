namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyMediaConfigT
{
	public EModifyActorMediaType Type { get; set; }

	public IModifyMediaConfigT()
	{
		Type = EModifyActorMediaType.ChangeMediaPlayDA;
	}
}
