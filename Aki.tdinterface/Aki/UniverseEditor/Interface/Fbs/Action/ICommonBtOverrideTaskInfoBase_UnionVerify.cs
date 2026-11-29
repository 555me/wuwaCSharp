using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ICommonBtOverrideTaskInfoBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICommonBtOverrideTaskInfoBase_Union)typeId switch
		{
			ICommonBtOverrideTaskInfoBase_Union.ICommonBtOverrideTaskInfoBase => ICommonBtOverrideTaskInfoBaseVerify.Verify(verifier, tablePos), 
			ICommonBtOverrideTaskInfoBase_Union.ICommonBtOverrideActionInfo => ICommonBtOverrideActionInfoVerify.Verify(verifier, tablePos), 
			ICommonBtOverrideTaskInfoBase_Union.ICommonBtOverrideConditionInfo => ICommonBtOverrideConditionInfoVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
