using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IStartSlidePerformType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IStartSlidePerformType_Union)typeId switch
		{
			IStartSlidePerformType_Union.IStartSlidePerformType => IStartSlidePerformTypeVerify.Verify(verifier, tablePos), 
			IStartSlidePerformType_Union.ISlopeSlidePerformStart => ISlopeSlidePerformStartVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
