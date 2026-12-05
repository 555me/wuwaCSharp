namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILimitPlayerMoveNewT
{
	public ELimitPlayOperation Type { get; set; }

	public bool Forward { get; set; }

	public bool Back { get; set; }

	public bool Left { get; set; }

	public bool Right { get; set; }

	public ILimitPlayerMoveNewT()
	{
		Type = ELimitPlayOperation.AllowCamera;
		Forward = false;
		Back = false;
		Left = false;
		Right = false;
	}
}
