using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IConnectorLogicType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IConnectorLogicType_Union)typeId switch
		{
			IConnectorLogicType_Union.IConnectorLogicType => IConnectorLogicTypeVerify.Verify(verifier, tablePos), 
			IConnectorLogicType_Union.IConnectorRange => IConnectorRangeVerify.Verify(verifier, tablePos), 
			IConnectorLogicType_Union.IConnectorPointToPointPathAdvance => IConnectorPointToPointPathAdvanceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
