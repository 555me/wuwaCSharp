namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemovePreloadLinkResourceT
{
	public ERemovePreloadResourceObjectType Type { get; set; }

	public int LinkResourceId { get; set; }

	public IRemovePreloadLinkResourceT()
	{
		Type = ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
		LinkResourceId = 0;
	}
}
