using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ICommonTip2Type_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICommonTip2Type_Union)typeId switch
		{
			ICommonTip2Type_Union.ICommonTip2Type => ICommonTip2TypeVerify.Verify(verifier, tablePos), 
			ICommonTip2Type_Union.ICommonTip2PrepareCountdown => ICommonTip2PrepareCountdownVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
