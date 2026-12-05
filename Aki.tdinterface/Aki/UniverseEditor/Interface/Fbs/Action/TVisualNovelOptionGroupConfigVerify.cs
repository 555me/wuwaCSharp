using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TVisualNovelOptionGroupConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVisualNovelOptionGroupConfig)typeId switch
		{
			TVisualNovelOptionGroupConfig.IVisualNovelOptionGroupFullScreen => IVisualNovelOptionGroupFullScreenVerify.Verify(verifier, tablePos), 
			TVisualNovelOptionGroupConfig.IVisualNovelOptionGroupNormal => IVisualNovelOptionGroupNormalVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
