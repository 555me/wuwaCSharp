using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITimeLimitOptionGroupBaseStyle_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITimeLimitOptionGroupBaseStyle_Union)typeId switch
		{
			ITimeLimitOptionGroupBaseStyle_Union.ITimeLimitOptionGroupBaseStyle => ITimeLimitOptionGroupBaseStyleVerify.Verify(verifier, tablePos), 
			ITimeLimitOptionGroupBaseStyle_Union.ITimeLimitOptionGroupDefault => ITimeLimitOptionGroupDefaultVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
