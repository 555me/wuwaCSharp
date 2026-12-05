using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class TConstraintValueVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TConstraintValue)typeId switch
		{
			TConstraintValue.IConstraintValueClamp => IConstraintValueClampVerify.Verify(verifier, tablePos), 
			TConstraintValue.IConstraintValueMax => IConstraintValueMaxVerify.Verify(verifier, tablePos), 
			TConstraintValue.IConstraintValueMin => IConstraintValueMinVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
