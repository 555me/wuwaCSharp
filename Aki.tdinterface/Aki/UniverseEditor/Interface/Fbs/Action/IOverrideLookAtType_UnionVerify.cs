using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IOverrideLookAtType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IOverrideLookAtType_Union)typeId switch
		{
			IOverrideLookAtType_Union.IOverrideLookAtType => IOverrideLookAtTypeVerify.Verify(verifier, tablePos), 
			IOverrideLookAtType_Union.ICheckFlowLookAt => ICheckFlowLookAtVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
