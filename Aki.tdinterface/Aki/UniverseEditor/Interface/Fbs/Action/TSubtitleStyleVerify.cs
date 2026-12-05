using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSubtitleStyleVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSubtitleStyle)typeId switch
		{
			TSubtitleStyle.ISubtitleStyleLevelA => ISubtitleStyleLevelAVerify.Verify(verifier, tablePos), 
			TSubtitleStyle.ISubtitleStyleNewLevelB => ISubtitleStyleNewLevelBVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
