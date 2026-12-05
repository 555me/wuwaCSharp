namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveDanmakuIntervalParamT
{
	public ELiveParamType Type { get; set; }

	public float SendInterval { get; set; }

	public ILiveDanmakuIntervalParamT()
	{
		Type = ELiveParamType.Heat;
		SendInterval = 0f;
	}
}
