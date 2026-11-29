namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILongPressInteractStyleConfigT
{
	public ELongPressInteractStyle Type { get; set; }

	public ILongPressInteractStyleConfigT()
	{
		Type = ELongPressInteractStyle.Default;
	}
}
