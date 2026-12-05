namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPickInteractComponentT
{
	public bool Disabled { get; set; }

	public IChessmanPickInteractionT PickInteractType { get; set; }

	public byte NullMask { get; set; }

	public IPickInteractComponentT()
	{
		Disabled = false;
		PickInteractType = null;
		NullMask = 0;
	}
}
