using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IBeamLayoutConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBeamLayoutConfig_Union)typeId switch
		{
			IBeamLayoutConfig_Union.IBeamLayoutConfig => IBeamLayoutConfigVerify.Verify(verifier, tablePos), 
			IBeamLayoutConfig_Union.IBeamLayoutConfigWall => IBeamLayoutConfigWallVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
