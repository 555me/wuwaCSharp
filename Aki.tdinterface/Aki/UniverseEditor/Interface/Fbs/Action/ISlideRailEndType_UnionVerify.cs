using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISlideRailEndType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISlideRailEndType_Union)typeId switch
		{
			ISlideRailEndType_Union.ISlideRailEndType => ISlideRailEndTypeVerify.Verify(verifier, tablePos), 
			ISlideRailEndType_Union.IPlayerSlideRailEnd => IPlayerSlideRailEndVerify.Verify(verifier, tablePos), 
			ISlideRailEndType_Union.IAiFollowerSlideRailEnd => IAiFollowerSlideRailEndVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
