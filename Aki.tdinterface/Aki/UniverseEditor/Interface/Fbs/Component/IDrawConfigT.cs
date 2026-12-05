namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDrawConfigT
{
	public int DrawDelay { get; set; }

	public int DrawTime { get; set; }

	public int DrawAlignTime { get; set; }

	public int DrawAlignHeight { get; set; }

	public string DrawCameraShake { get; set; }

	public IDrawConfigT()
	{
		DrawDelay = 0;
		DrawTime = 0;
		DrawAlignTime = 0;
		DrawAlignHeight = 0;
		DrawCameraShake = null;
	}
}
