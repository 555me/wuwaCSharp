using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class THookLockScreenDetectTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (THookLockScreenDetectType)typeId switch
		{
			THookLockScreenDetectType.IHookLockScreenDetectTypeCentralEllipse => IHookLockScreenDetectTypeCentralEllipseVerify.Verify(verifier, tablePos), 
			THookLockScreenDetectType.IHookLockScreenDetectTypeFullScreen => IHookLockScreenDetectTypeFullScreenVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
