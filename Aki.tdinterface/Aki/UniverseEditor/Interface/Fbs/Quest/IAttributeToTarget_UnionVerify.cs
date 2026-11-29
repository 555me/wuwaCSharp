using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IAttributeToTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAttributeToTarget_Union)typeId switch
		{
			IAttributeToTarget_Union.IAttributeToTarget => IAttributeToTargetVerify.Verify(verifier, tablePos), 
			IAttributeToTarget_Union.IHealthAttributeToTarget => IHealthAttributeToTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
