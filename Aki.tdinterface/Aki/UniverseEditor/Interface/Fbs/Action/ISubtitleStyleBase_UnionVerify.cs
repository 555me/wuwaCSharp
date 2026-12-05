using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISubtitleStyleBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISubtitleStyleBase_Union)typeId switch
		{
			ISubtitleStyleBase_Union.ISubtitleStyleBase => ISubtitleStyleBaseVerify.Verify(verifier, tablePos), 
			ISubtitleStyleBase_Union.ISubtitleStyleLevelA => ISubtitleStyleLevelAVerify.Verify(verifier, tablePos), 
			ISubtitleStyleBase_Union.ISubtitleStyleNewLevelB => ISubtitleStyleNewLevelBVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
