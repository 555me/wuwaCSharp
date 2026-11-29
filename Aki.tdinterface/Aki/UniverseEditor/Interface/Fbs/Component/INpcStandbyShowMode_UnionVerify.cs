using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class INpcStandbyShowMode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INpcStandbyShowMode_Union)typeId switch
		{
			INpcStandbyShowMode_Union.INpcStandbyShowMode => INpcStandbyShowModeVerify.Verify(verifier, tablePos), 
			INpcStandbyShowMode_Union.INpcStandbyShowFinitely => INpcStandbyShowFinitelyVerify.Verify(verifier, tablePos), 
			INpcStandbyShowMode_Union.INpcStandbyShowLooply => INpcStandbyShowLooplyVerify.Verify(verifier, tablePos), 
			INpcStandbyShowMode_Union.INpcStandbySit => INpcStandbySitVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
