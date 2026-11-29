namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITransitionPopupConfigT
{
	public float Duration { get; set; }

	public TTransitionPopupStyleUnion PopupStyle { get; set; }

	public byte NullMask { get; set; }

	public ITransitionPopupConfigT()
	{
		Duration = 0f;
		PopupStyle = null;
		NullMask = 0;
	}
}
