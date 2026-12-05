namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILongPressInteractStyleConfigTimeBackInteractT
{
	public ELongPressInteractStyle Type { get; set; }

	public string TidContent { get; set; }

	public float StartProgress { get; set; }

	public byte NullMask { get; set; }

	public ILongPressInteractStyleConfigTimeBackInteractT()
	{
		Type = ELongPressInteractStyle.Default;
		TidContent = null;
		StartProgress = 0f;
		NullMask = 0;
	}
}
