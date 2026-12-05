namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkBackgroundSpineImageT
{
	public ETalkBackgroundType Type { get; set; }

	public int Id { get; set; }

	public bool IsLoop { get; set; }

	public byte NullMask { get; set; }

	public ITalkBackgroundSpineImageT()
	{
		Type = ETalkBackgroundType.Clean;
		Id = 0;
		IsLoop = false;
		NullMask = 0;
	}
}
