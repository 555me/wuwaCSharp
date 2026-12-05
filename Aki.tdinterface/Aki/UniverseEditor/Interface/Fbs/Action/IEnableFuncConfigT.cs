namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableFuncConfigT
{
	public float DelayDuration { get; set; }

	public bool IsEnableEsc { get; set; }

	public bool IsEnablePhoto { get; set; }

	public byte NullMask { get; set; }

	public IEnableFuncConfigT()
	{
		DelayDuration = 0f;
		IsEnableEsc = false;
		IsEnablePhoto = false;
		NullMask = 0;
	}
}
