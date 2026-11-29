using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ICharacterConnectorLogicType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICharacterConnectorLogicType_Union)typeId switch
		{
			ICharacterConnectorLogicType_Union.ICharacterConnectorLogicType => ICharacterConnectorLogicTypeVerify.Verify(verifier, tablePos), 
			ICharacterConnectorLogicType_Union.ICharacterConnectorRange => ICharacterConnectorRangeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
