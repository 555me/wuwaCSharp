namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerAiControlBaseT
{
	public EPlayerAiControlType Type { get; set; }

	public IPlayerAiControlBaseT()
	{
		Type = EPlayerAiControlType.Enable;
	}
}
