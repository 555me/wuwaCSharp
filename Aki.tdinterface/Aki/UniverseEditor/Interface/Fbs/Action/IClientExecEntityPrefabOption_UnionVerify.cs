using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IClientExecEntityPrefabOption_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IClientExecEntityPrefabOption_Union)typeId switch
		{
			IClientExecEntityPrefabOption_Union.IClientExecEntityPrefabOption => IClientExecEntityPrefabOptionVerify.Verify(verifier, tablePos), 
			IClientExecEntityPrefabOption_Union.IClientModifyEntityPrefabParams => IClientModifyEntityPrefabParamsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
