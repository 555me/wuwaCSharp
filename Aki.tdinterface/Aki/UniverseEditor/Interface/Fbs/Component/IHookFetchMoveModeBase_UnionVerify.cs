using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IHookFetchMoveModeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IHookFetchMoveModeBase_Union)typeId switch
		{
			IHookFetchMoveModeBase_Union.IHookFetchMoveModeBase => IHookFetchMoveModeBaseVerify.Verify(verifier, tablePos), 
			IHookFetchMoveModeBase_Union.IHookFetchMoveUniform => IHookFetchMoveUniformVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
