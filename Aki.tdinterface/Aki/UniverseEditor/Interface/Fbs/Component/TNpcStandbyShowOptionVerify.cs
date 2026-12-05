using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TNpcStandbyShowOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TNpcStandbyShowOption)typeId switch
		{
			TNpcStandbyShowOption.INpcStandbyShowFinitely => INpcStandbyShowFinitelyVerify.Verify(verifier, tablePos), 
			TNpcStandbyShowOption.INpcStandbyShowLooply => INpcStandbyShowLooplyVerify.Verify(verifier, tablePos), 
			TNpcStandbyShowOption.INpcStandbySit => INpcStandbySitVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
