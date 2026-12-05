using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IProgramSpecialConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IProgramSpecialConfigBase_Union)typeId switch
		{
			IProgramSpecialConfigBase_Union.IProgramSpecialConfigBase => IProgramSpecialConfigBaseVerify.Verify(verifier, tablePos), 
			IProgramSpecialConfigBase_Union.IMp4UiReplaceMaterial => IMp4UiReplaceMaterialVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
