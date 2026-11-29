using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TSceneItemSeqEventCbTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSceneItemSeqEventCbType)typeId switch
		{
			TSceneItemSeqEventCbType.IAnEvent => IAnEventVerify.Verify(verifier, tablePos), 
			TSceneItemSeqEventCbType.IAnsEvent => IAnsEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
