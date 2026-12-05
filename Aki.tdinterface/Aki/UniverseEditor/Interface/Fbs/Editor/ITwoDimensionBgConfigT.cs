namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class ITwoDimensionBgConfigT
{
	public string BgUrl { get; set; }

	public int Width { get; set; }

	public int Height { get; set; }

	public float Scale { get; set; }

	public ITwoDimensionBgConfigT()
	{
		BgUrl = null;
		Width = 0;
		Height = 0;
		Scale = 0f;
	}
}
