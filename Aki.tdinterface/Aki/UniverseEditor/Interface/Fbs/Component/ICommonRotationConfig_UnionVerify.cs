using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ICommonRotationConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICommonRotationConfig_Union)typeId switch
		{
			ICommonRotationConfig_Union.ICommonRotationConfig => ICommonRotationConfigVerify.Verify(verifier, tablePos), 
			ICommonRotationConfig_Union.IRotationConfig => IRotationConfigVerify.Verify(verifier, tablePos), 
			ICommonRotationConfig_Union.IKeyRotatorConfig => IKeyRotatorConfigVerify.Verify(verifier, tablePos), 
			ICommonRotationConfig_Union.IAxisAngleMethodConfig => IAxisAngleMethodConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
