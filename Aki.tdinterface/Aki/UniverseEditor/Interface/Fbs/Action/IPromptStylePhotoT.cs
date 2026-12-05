namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPromptStylePhotoT
{
	public EPromptStyle Type { get; set; }

	public IPromptStylePhotoT()
	{
		Type = EPromptStyle.Default;
	}
}
