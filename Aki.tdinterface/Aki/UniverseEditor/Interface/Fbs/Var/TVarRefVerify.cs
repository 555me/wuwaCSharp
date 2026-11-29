using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class TVarRefVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVarRef)typeId switch
		{
			TVarRef.IConstVarRef => IConstVarRefVerify.Verify(verifier, tablePos), 
			TVarRef.IGlobalVarRef => IGlobalVarRefVerify.Verify(verifier, tablePos), 
			TVarRef.IOtherVarRef => IOtherVarRefVerify.Verify(verifier, tablePos), 
			TVarRef.ISelfVarRef => ISelfVarRefVerify.Verify(verifier, tablePos), 
			TVarRef.ISystemVarRef => ISystemVarRefVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
