using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITalkEffectType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITalkEffectType_Union)typeId switch
		{
			ITalkEffectType_Union.ITalkEffectType => ITalkEffectTypeVerify.Verify(verifier, tablePos), 
			ITalkEffectType_Union.ITalkCommonEffect => ITalkCommonEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
