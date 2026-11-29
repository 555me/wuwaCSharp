using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSwitchSubLevelsVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSwitchSubLevels)typeId switch
		{
			TSwitchSubLevels.IPreloadSubLevels => IPreloadSubLevelsVerify.Verify(verifier, tablePos), 
			TSwitchSubLevels.ISwitchPermission => ISwitchPermissionVerify.Verify(verifier, tablePos), 
			TSwitchSubLevels.ISwitchSubLevelsDirectly => ISwitchSubLevelsDirectlyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
