using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TAttachTimingVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAttachTiming)typeId switch
		{
			TAttachTiming.IDefaultAttachTiming => IDefaultAttachTimingVerify.Verify(verifier, tablePos), 
			TAttachTiming.IOnEntityStateChangeAttachTiming => IOnEntityStateChangeAttachTimingVerify.Verify(verifier, tablePos), 
			TAttachTiming.IOnMoveWithSplineEndAttachTiming => IOnMoveWithSplineEndAttachTimingVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
