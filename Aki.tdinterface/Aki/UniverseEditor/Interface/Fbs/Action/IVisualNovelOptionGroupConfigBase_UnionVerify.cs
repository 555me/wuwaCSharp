using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVisualNovelOptionGroupConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVisualNovelOptionGroupConfigBase_Union)typeId switch
		{
			IVisualNovelOptionGroupConfigBase_Union.IVisualNovelOptionGroupConfigBase => IVisualNovelOptionGroupConfigBaseVerify.Verify(verifier, tablePos), 
			IVisualNovelOptionGroupConfigBase_Union.IVisualNovelOptionGroupNormal => IVisualNovelOptionGroupNormalVerify.Verify(verifier, tablePos), 
			IVisualNovelOptionGroupConfigBase_Union.IVisualNovelOptionGroupFullScreen => IVisualNovelOptionGroupFullScreenVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
