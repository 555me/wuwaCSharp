using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITimeScaleType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITimeScaleType_Union)typeId switch
		{
			ITimeScaleType_Union.ITimeScaleType => ITimeScaleTypeVerify.Verify(verifier, tablePos), 
			ITimeScaleType_Union.ISetGlobalTimeScale => ISetGlobalTimeScaleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
