namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IScaleMapDataT
{
	public string Key { get; set; }

	public float Scale { get; set; }

	public IScaleMapDataT()
	{
		Key = null;
		Scale = 0f;
	}
}
