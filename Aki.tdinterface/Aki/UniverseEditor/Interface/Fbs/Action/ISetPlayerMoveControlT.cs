namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetPlayerMoveControlT
{
	public int Left { get; set; }

	public int Right { get; set; }

	public int Forward { get; set; }

	public int Back { get; set; }

	public ISetPlayerMoveControlT()
	{
		Left = 0;
		Right = 0;
		Forward = 0;
		Back = 0;
	}
}
