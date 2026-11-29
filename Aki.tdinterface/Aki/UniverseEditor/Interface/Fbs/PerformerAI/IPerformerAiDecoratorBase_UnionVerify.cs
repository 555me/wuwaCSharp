using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public static class IPerformerAiDecoratorBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPerformerAiDecoratorBase_Union)typeId switch
		{
			IPerformerAiDecoratorBase_Union.IPerformerAiDecoratorBase => IPerformerAiDecoratorBaseVerify.Verify(verifier, tablePos), 
			IPerformerAiDecoratorBase_Union.IPerformerAiConditionDecorator => IPerformerAiConditionDecoratorVerify.Verify(verifier, tablePos), 
			IPerformerAiDecoratorBase_Union.IPerformerAiAlwaysFalseDecorator => IPerformerAiAlwaysFalseDecoratorVerify.Verify(verifier, tablePos), 
			IPerformerAiDecoratorBase_Union.IPerformerAiAlwaysTrueDecorator => IPerformerAiAlwaysTrueDecoratorVerify.Verify(verifier, tablePos), 
			IPerformerAiDecoratorBase_Union.IPerformerAiDoOnceDecorator => IPerformerAiDoOnceDecoratorVerify.Verify(verifier, tablePos), 
			IPerformerAiDecoratorBase_Union.IPerformerAiCoolDownDecorator => IPerformerAiCoolDownDecoratorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
