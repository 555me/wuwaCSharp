using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISportConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISportConfig_Union)typeId switch
		{
			ISportConfig_Union.ISportConfig => ISportConfigVerify.Verify(verifier, tablePos), 
			ISportConfig_Union.ISkiConfig => ISkiConfigVerify.Verify(verifier, tablePos), 
			ISportConfig_Union.ISlideConfig => ISlideConfigVerify.Verify(verifier, tablePos), 
			ISportConfig_Union.IPetalGrabConfig => IPetalGrabConfigVerify.Verify(verifier, tablePos), 
			ISportConfig_Union.IPetalFlyConfig => IPetalFlyConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
