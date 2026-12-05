using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public static class TCommonBtDecoratorVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCommonBtDecorator)typeId switch
		{
			TCommonBtDecorator.ICommonBtAlwaysFalseDecorator => ICommonBtAlwaysFalseDecoratorVerify.Verify(verifier, tablePos), 
			TCommonBtDecorator.ICommonBtAlwaysTrueDecorator => ICommonBtAlwaysTrueDecoratorVerify.Verify(verifier, tablePos), 
			TCommonBtDecorator.ICommonBtConditionDecorator => ICommonBtConditionDecoratorVerify.Verify(verifier, tablePos), 
			TCommonBtDecorator.ICommonBtCoolDownDecorator => ICommonBtCoolDownDecoratorVerify.Verify(verifier, tablePos), 
			TCommonBtDecorator.ICommonBtDoOnceDecorator => ICommonBtDoOnceDecoratorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
