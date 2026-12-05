using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPasserbyNpcExitTimingBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPasserbyNpcExitTimingBase_Union)typeId switch
		{
			IPasserbyNpcExitTimingBase_Union.IPasserbyNpcExitTimingBase => IPasserbyNpcExitTimingBaseVerify.Verify(verifier, tablePos), 
			IPasserbyNpcExitTimingBase_Union.IPasserbyNpcLiftStopExitTiming => IPasserbyNpcLiftStopExitTimingVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
