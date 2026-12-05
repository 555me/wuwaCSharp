using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public static class ICommonBtDecoratorBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICommonBtDecoratorBase_Union)typeId switch
		{
			ICommonBtDecoratorBase_Union.ICommonBtDecoratorBase => ICommonBtDecoratorBaseVerify.Verify(verifier, tablePos), 
			ICommonBtDecoratorBase_Union.ICommonBtConditionDecorator => ICommonBtConditionDecoratorVerify.Verify(verifier, tablePos), 
			ICommonBtDecoratorBase_Union.ICommonBtAlwaysFalseDecorator => ICommonBtAlwaysFalseDecoratorVerify.Verify(verifier, tablePos), 
			ICommonBtDecoratorBase_Union.ICommonBtAlwaysTrueDecorator => ICommonBtAlwaysTrueDecoratorVerify.Verify(verifier, tablePos), 
			ICommonBtDecoratorBase_Union.ICommonBtDoOnceDecorator => ICommonBtDoOnceDecoratorVerify.Verify(verifier, tablePos), 
			ICommonBtDecoratorBase_Union.ICommonBtCoolDownDecorator => ICommonBtCoolDownDecoratorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
