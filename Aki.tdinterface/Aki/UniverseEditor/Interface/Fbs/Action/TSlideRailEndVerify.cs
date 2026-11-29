using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSlideRailEndVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSlideRailEnd)typeId switch
		{
			TSlideRailEnd.IAiFollowerSlideRailEnd => IAiFollowerSlideRailEndVerify.Verify(verifier, tablePos), 
			TSlideRailEnd.IPlayerSlideRailEnd => IPlayerSlideRailEndVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
