namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitleConfigT
{
	public TSceneUiSubtitlePositionUnion Position { get; set; }

	public bool LockFacingCamera { get; set; }

	public bool IsOccluded { get; set; }

	public ISceneUiSubtitleLocalizationConfigT LocalizationConfig { get; set; }

	public byte NullMask { get; set; }

	public ISceneUiSubtitleConfigT()
	{
		Position = null;
		LockFacingCamera = false;
		IsOccluded = false;
		LocalizationConfig = null;
		NullMask = 0;
	}
}
