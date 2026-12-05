using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class INoiseRemovalBoarderBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INoiseRemovalBoarderBase_Union)typeId switch
		{
			INoiseRemovalBoarderBase_Union.INoiseRemovalBoarderBase => INoiseRemovalBoarderBaseVerify.Verify(verifier, tablePos), 
			INoiseRemovalBoarderBase_Union.INoiseRemovalBoxBoarder => INoiseRemovalBoxBoarderVerify.Verify(verifier, tablePos), 
			INoiseRemovalBoarderBase_Union.INoiseRemovalSphereBoarder => INoiseRemovalSphereBoarderVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
