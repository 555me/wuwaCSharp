using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISwitchSubLevels_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISwitchSubLevels_Union)typeId switch
		{
			ISwitchSubLevels_Union.ISwitchSubLevels => ISwitchSubLevelsVerify.Verify(verifier, tablePos), 
			ISwitchSubLevels_Union.ISwitchSubLevelsDirectly => ISwitchSubLevelsDirectlyVerify.Verify(verifier, tablePos), 
			ISwitchSubLevels_Union.IPreloadSubLevels => IPreloadSubLevelsVerify.Verify(verifier, tablePos), 
			ISwitchSubLevels_Union.ISwitchPermission => ISwitchPermissionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
