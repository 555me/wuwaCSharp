using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IEffectSplineCreationMode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEffectSplineCreationMode_Union)typeId switch
		{
			IEffectSplineCreationMode_Union.IEffectSplineCreationMode => IEffectSplineCreationModeVerify.Verify(verifier, tablePos), 
			IEffectSplineCreationMode_Union.IEffectSplineWholeLineMode => IEffectSplineWholeLineModeVerify.Verify(verifier, tablePos), 
			IEffectSplineCreationMode_Union.IEffectSplineEquidistantPointMode => IEffectSplineEquidistantPointModeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
