using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class IBuffDurationBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBuffDurationBase_Union)typeId switch
		{
			IBuffDurationBase_Union.IBuffDurationBase => IBuffDurationBaseVerify.Verify(verifier, tablePos), 
			IBuffDurationBase_Union.IBuffDurationInstant => IBuffDurationInstantVerify.Verify(verifier, tablePos), 
			IBuffDurationBase_Union.IBuffDurationPermanent => IBuffDurationPermanentVerify.Verify(verifier, tablePos), 
			IBuffDurationBase_Union.IBuffHasDuration => IBuffHasDurationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
