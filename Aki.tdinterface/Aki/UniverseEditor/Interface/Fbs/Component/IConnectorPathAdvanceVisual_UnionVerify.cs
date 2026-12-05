using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IConnectorPathAdvanceVisual_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IConnectorPathAdvanceVisual_Union)typeId switch
		{
			IConnectorPathAdvanceVisual_Union.IConnectorPathAdvanceVisual => IConnectorPathAdvanceVisualVerify.Verify(verifier, tablePos), 
			IConnectorPathAdvanceVisual_Union.IConnectorPathAdvanceVasePlantVisual => IConnectorPathAdvanceVasePlantVisualVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
