using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IHookLockScreenDetectTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IHookLockScreenDetectTypeBase_Union)typeId switch
		{
			IHookLockScreenDetectTypeBase_Union.IHookLockScreenDetectTypeBase => IHookLockScreenDetectTypeBaseVerify.Verify(verifier, tablePos), 
			IHookLockScreenDetectTypeBase_Union.IHookLockScreenDetectTypeCentralEllipse => IHookLockScreenDetectTypeCentralEllipseVerify.Verify(verifier, tablePos), 
			IHookLockScreenDetectTypeBase_Union.IHookLockScreenDetectTypeFullScreen => IHookLockScreenDetectTypeFullScreenVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
