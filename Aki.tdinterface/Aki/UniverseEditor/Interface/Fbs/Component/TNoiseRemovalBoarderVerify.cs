using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TNoiseRemovalBoarderVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TNoiseRemovalBoarder)typeId switch
		{
			TNoiseRemovalBoarder.INoiseRemovalBoxBoarder => INoiseRemovalBoxBoarderVerify.Verify(verifier, tablePos), 
			TNoiseRemovalBoarder.INoiseRemovalSphereBoarder => INoiseRemovalSphereBoarderVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
