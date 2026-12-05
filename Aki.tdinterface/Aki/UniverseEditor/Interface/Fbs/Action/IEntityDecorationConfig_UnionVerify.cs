using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IEntityDecorationConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEntityDecorationConfig_Union)typeId switch
		{
			IEntityDecorationConfig_Union.IEntityDecorationConfig => IEntityDecorationConfigVerify.Verify(verifier, tablePos), 
			IEntityDecorationConfig_Union.IAddEntityDecoration => IAddEntityDecorationVerify.Verify(verifier, tablePos), 
			IEntityDecorationConfig_Union.IRemoveEntityDecoration => IRemoveEntityDecorationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
