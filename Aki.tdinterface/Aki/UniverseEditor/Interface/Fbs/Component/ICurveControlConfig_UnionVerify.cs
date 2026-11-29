using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ICurveControlConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICurveControlConfig_Union)typeId switch
		{
			ICurveControlConfig_Union.ICurveControlConfig => ICurveControlConfigVerify.Verify(verifier, tablePos), 
			ICurveControlConfig_Union.IChargeSlashControl => IChargeSlashControlVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
