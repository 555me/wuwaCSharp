namespace Aki.UniverseEditor.Interface.Fbs.Actor;

public class IActorRefT
{
	public string ActorName { get; set; }

	public string PathName { get; set; }

	public EActorPlatform Platform { get; set; }

	public byte NullMask { get; set; }

	public IActorRefT()
	{
		ActorName = null;
		PathName = null;
		Platform = EActorPlatform.Desktop;
		NullMask = 0;
	}
}
