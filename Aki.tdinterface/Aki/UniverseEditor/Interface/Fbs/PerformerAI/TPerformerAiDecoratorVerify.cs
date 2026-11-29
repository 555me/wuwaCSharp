using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public static class TPerformerAiDecoratorVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPerformerAiDecorator)typeId switch
		{
			TPerformerAiDecorator.IPerformerAiAlwaysFalseDecorator => IPerformerAiAlwaysFalseDecoratorVerify.Verify(verifier, tablePos), 
			TPerformerAiDecorator.IPerformerAiAlwaysTrueDecorator => IPerformerAiAlwaysTrueDecoratorVerify.Verify(verifier, tablePos), 
			TPerformerAiDecorator.IPerformerAiConditionDecorator => IPerformerAiConditionDecoratorVerify.Verify(verifier, tablePos), 
			TPerformerAiDecorator.IPerformerAiCoolDownDecorator => IPerformerAiCoolDownDecoratorVerify.Verify(verifier, tablePos), 
			TPerformerAiDecorator.IPerformerAiDoOnceDecorator => IPerformerAiDoOnceDecoratorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
