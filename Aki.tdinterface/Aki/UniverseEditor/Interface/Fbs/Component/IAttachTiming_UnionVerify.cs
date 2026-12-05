using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IAttachTiming_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAttachTiming_Union)typeId switch
		{
			IAttachTiming_Union.IAttachTiming => IAttachTimingVerify.Verify(verifier, tablePos), 
			IAttachTiming_Union.IDefaultAttachTiming => IDefaultAttachTimingVerify.Verify(verifier, tablePos), 
			IAttachTiming_Union.IOnMoveWithSplineEndAttachTiming => IOnMoveWithSplineEndAttachTimingVerify.Verify(verifier, tablePos), 
			IAttachTiming_Union.IOnEntityStateChangeAttachTiming => IOnEntityStateChangeAttachTimingVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
