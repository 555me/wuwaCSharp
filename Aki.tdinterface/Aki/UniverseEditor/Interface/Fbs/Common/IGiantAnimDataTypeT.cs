namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantAnimDataTypeT
{
	public EGiantAnimationType Type { get; set; }

	public IGiantAnimDataTypeT()
	{
		Type = EGiantAnimationType.Idle;
	}
}
