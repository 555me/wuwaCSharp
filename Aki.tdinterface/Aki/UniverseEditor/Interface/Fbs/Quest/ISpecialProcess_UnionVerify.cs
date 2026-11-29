using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ISpecialProcess_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISpecialProcess_Union)typeId switch
		{
			ISpecialProcess_Union.ISpecialProcess => ISpecialProcessVerify.Verify(verifier, tablePos), 
			ISpecialProcess_Union.ILowMemorySceneSwitch => ILowMemorySceneSwitchVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
