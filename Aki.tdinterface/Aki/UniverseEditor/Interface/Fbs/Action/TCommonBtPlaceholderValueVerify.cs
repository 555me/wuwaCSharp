using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TCommonBtPlaceholderValueVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCommonBtPlaceholderValue)typeId switch
		{
			TCommonBtPlaceholderValue.ICommonBtOverrideActionInfo => ICommonBtOverrideActionInfoVerify.Verify(verifier, tablePos), 
			TCommonBtPlaceholderValue.ICommonBtOverrideConditionInfo => ICommonBtOverrideConditionInfoVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
