namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPreloadLinkResourceT
{
	public EPreloadObjectType Type { get; set; }

	public int LinkResourceId { get; set; }

	public IPreloadLinkResourceT()
	{
		Type = EPreloadObjectType.PreloadTrialCharacterForSkill;
		LinkResourceId = 0;
	}
}
