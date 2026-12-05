namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisablePlayerAiControlT
{
	public EPlayerAiControlType Type { get; set; }

	public IDisablePlayerAiControlT()
	{
		Type = EPlayerAiControlType.Enable;
	}
}
