using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TClientEventVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TClientEvent)typeId switch
		{
			TClientEvent.IClientUiEvent => IClientUiEventVerify.Verify(verifier, tablePos), 
			TClientEvent.ISelfClientEvent => ISelfClientEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
