using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISceneItemSeqEventCbType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISceneItemSeqEventCbType_Union)typeId switch
		{
			ISceneItemSeqEventCbType_Union.ISceneItemSeqEventCbType => ISceneItemSeqEventCbTypeVerify.Verify(verifier, tablePos), 
			ISceneItemSeqEventCbType_Union.IAnsEvent => IAnsEventVerify.Verify(verifier, tablePos), 
			ISceneItemSeqEventCbType_Union.IAnEvent => IAnEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
