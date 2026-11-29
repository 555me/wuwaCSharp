namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPathLineFacingCustomDirectionT
{
	public EPathLineFacingType Type { get; set; }

	public float Yaw { get; set; }

	public IPathLineFacingCustomDirectionT()
	{
		Type = EPathLineFacingType.Current;
		Yaw = 0f;
	}
}
