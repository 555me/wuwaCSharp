using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISlidePerformType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISlidePerformType_Union)typeId switch
		{
			ISlidePerformType_Union.ISlidePerformType => ISlidePerformTypeVerify.Verify(verifier, tablePos), 
			ISlidePerformType_Union.ISlopeSlidePerform => ISlopeSlidePerformVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
