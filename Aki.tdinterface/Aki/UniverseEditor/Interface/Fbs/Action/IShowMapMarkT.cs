namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowMapMarkT
{
	public EMapMarkState Type { get; set; }

	public int MarkId { get; set; }

	public bool IsFocusOnFirstShow { get; set; }

	public byte NullMask { get; set; }

	public IShowMapMarkT()
	{
		Type = EMapMarkState.Show;
		MarkId = 0;
		IsFocusOnFirstShow = false;
		NullMask = 0;
	}
}
