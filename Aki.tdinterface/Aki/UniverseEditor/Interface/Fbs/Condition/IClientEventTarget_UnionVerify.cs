using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IClientEventTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IClientEventTarget_Union)typeId switch
		{
			IClientEventTarget_Union.IClientEventTarget => IClientEventTargetVerify.Verify(verifier, tablePos), 
			IClientEventTarget_Union.ISelfClientEvent => ISelfClientEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
