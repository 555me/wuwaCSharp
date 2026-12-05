namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveForceDanmakuParamT
{
	public ELiveParamType Type { get; set; }

	public ELiveForceDanmakuState State { get; set; }

	public ILiveForceDanmakuParamT()
	{
		Type = ELiveParamType.Heat;
		State = ELiveForceDanmakuState.Force;
	}
}
