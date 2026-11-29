namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAwakePosTypeT
{
	public EAwakePosType Type { get; set; }

	public IAwakePosTypeT()
	{
		Type = EAwakePosType.TransformVar;
	}
}
