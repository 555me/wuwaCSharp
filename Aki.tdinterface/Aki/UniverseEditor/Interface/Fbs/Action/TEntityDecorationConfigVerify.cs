using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TEntityDecorationConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEntityDecorationConfig)typeId switch
		{
			TEntityDecorationConfig.IAddEntityDecoration => IAddEntityDecorationVerify.Verify(verifier, tablePos), 
			TEntityDecorationConfig.IRemoveEntityDecoration => IRemoveEntityDecorationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
