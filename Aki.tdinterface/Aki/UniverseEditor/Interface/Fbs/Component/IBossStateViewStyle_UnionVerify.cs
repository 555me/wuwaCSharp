using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IBossStateViewStyle_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBossStateViewStyle_Union)typeId switch
		{
			IBossStateViewStyle_Union.IBossStateViewStyle => IBossStateViewStyleVerify.Verify(verifier, tablePos), 
			IBossStateViewStyle_Union.IDoubleViewBossStateViewStyle => IDoubleViewBossStateViewStyleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
