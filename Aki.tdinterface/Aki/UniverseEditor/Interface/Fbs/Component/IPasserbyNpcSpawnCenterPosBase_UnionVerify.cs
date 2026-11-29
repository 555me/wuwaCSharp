using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPasserbyNpcSpawnCenterPosBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPasserbyNpcSpawnCenterPosBase_Union)typeId switch
		{
			IPasserbyNpcSpawnCenterPosBase_Union.IPasserbyNpcSpawnCenterPosBase => IPasserbyNpcSpawnCenterPosBaseVerify.Verify(verifier, tablePos), 
			IPasserbyNpcSpawnCenterPosBase_Union.IPasserbyNpcSelfSpawnCenterPos => IPasserbyNpcSelfSpawnCenterPosVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
