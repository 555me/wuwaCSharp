namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPictureCaptionConfigT
{
	public string PictureCaption { get; set; }

	public string UiPrefabId { get; set; }

	public float Duration { get; set; }

	public IUiAnimConfigT UiAnimConfig { get; set; }

	public IPictureCaptionConfigT()
	{
		PictureCaption = null;
		UiPrefabId = null;
		Duration = 0f;
		UiAnimConfig = null;
	}
}
