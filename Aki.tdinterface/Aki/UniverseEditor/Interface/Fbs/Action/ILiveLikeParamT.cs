namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveLikeParamT
{
	public ELiveParamType Type { get; set; }

	public ELiveLikeState State { get; set; }

	public ILiveLikeParamT()
	{
		Type = ELiveParamType.Heat;
		State = ELiveLikeState.Enable;
	}
}
