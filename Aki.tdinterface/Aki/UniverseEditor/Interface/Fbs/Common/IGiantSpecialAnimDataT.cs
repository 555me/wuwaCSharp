namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantSpecialAnimDataT
{
	public EGiantAnimationType Type { get; set; }

	public string MontagePath { get; set; }

	public bool IsCanBeInterrupt { get; set; }

	public byte NullMask { get; set; }

	public IGiantSpecialAnimDataT()
	{
		Type = EGiantAnimationType.Idle;
		MontagePath = null;
		IsCanBeInterrupt = false;
		NullMask = 0;
	}
}
