namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPortraitTransformT
{
	public int PosX { get; set; }

	public int PosY { get; set; }

	public float Scale { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPortraitTransformT()
	{
		PosX = 0;
		PosY = 0;
		Scale = 0f;
		NullMask = 0;
	}
}
