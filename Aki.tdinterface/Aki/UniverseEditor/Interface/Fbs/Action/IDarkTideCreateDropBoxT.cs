namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDarkTideCreateDropBoxT
{
	public IAwakeWithTransformVarT Position { get; set; }

	public int BoxId { get; set; }

	public IDarkTideCreateDropBoxT()
	{
		Position = null;
		BoxId = 0;
	}
}
