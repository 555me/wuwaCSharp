using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TFastReturnPosVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFastReturnPos)typeId switch
		{
			TFastReturnPos.IFastReturnEntityPos => IFastReturnEntityPosVerify.Verify(verifier, tablePos), 
			TFastReturnPos.IFastReturnGravityEntityPos => IFastReturnGravityEntityPosVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
