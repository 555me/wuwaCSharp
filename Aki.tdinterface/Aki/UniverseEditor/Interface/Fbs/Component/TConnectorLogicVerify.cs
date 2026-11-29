using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TConnectorLogicVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TConnectorLogic)typeId switch
		{
			TConnectorLogic.IConnectorPointToPointPathAdvance => IConnectorPointToPointPathAdvanceVerify.Verify(verifier, tablePos), 
			TConnectorLogic.IConnectorRange => IConnectorRangeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
