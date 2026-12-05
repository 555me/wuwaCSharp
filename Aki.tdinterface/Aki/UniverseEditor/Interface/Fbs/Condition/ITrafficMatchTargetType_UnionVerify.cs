using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ITrafficMatchTargetType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITrafficMatchTargetType_Union)typeId switch
		{
			ITrafficMatchTargetType_Union.ITrafficMatchTargetType => ITrafficMatchTargetTypeVerify.Verify(verifier, tablePos), 
			ITrafficMatchTargetType_Union.ITrafficMatchTargetByEntityLogic => ITrafficMatchTargetByEntityLogicVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
