namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public class IPerformerAiCoolDownDecoratorT
{
	public EPerformerAiDecoratorType Type { get; set; }

	public int CoolDown { get; set; }

	public IPerformerAiCoolDownDecoratorT()
	{
		Type = EPerformerAiDecoratorType.Condition;
		CoolDown = 0;
	}
}
