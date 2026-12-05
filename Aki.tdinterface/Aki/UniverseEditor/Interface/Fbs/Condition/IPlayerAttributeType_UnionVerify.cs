using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IPlayerAttributeType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPlayerAttributeType_Union)typeId switch
		{
			IPlayerAttributeType_Union.IPlayerAttributeType => IPlayerAttributeTypeVerify.Verify(verifier, tablePos), 
			IPlayerAttributeType_Union.IHealthAttribute => IHealthAttributeVerify.Verify(verifier, tablePos), 
			IPlayerAttributeType_Union.IStabilityPointAttribute => IStabilityPointAttributeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
