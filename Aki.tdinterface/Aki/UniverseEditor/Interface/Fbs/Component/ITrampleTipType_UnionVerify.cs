using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ITrampleTipType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITrampleTipType_Union)typeId switch
		{
			ITrampleTipType_Union.ITrampleTipType => ITrampleTipTypeVerify.Verify(verifier, tablePos), 
			ITrampleTipType_Union.ICountDownTextTip => ICountDownTextTipVerify.Verify(verifier, tablePos), 
			ITrampleTipType_Union.IMechaTrackCountDownTip => IMechaTrackCountDownTipVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
