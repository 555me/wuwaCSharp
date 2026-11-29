namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPathLineFacingCurrentDirectionT
{
	public EPathLineFacingType Type { get; set; }

	public float YawOffset { get; set; }

	public byte NullMask { get; set; }

	public IPathLineFacingCurrentDirectionT()
	{
		Type = EPathLineFacingType.Current;
		YawOffset = 0f;
		NullMask = 0;
	}
}
