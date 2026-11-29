namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISpawnSceneUiSubtitleT
{
	public ESceneUiSubtitleOperationType Type { get; set; }

	public string Mark { get; set; }

	public TSceneUiSubtitleStyleUnion Style { get; set; }

	public TSceneUiSubtitleTextUnion Text { get; set; }

	public bool RemoveAfterPlay { get; set; }

	public byte NullMask { get; set; }

	public ISpawnSceneUiSubtitleT()
	{
		Type = ESceneUiSubtitleOperationType.Spawn;
		Mark = null;
		Style = null;
		Text = null;
		RemoveAfterPlay = false;
		NullMask = 0;
	}
}
