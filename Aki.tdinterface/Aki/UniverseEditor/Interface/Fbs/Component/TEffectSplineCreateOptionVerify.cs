using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TEffectSplineCreateOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEffectSplineCreateOption)typeId switch
		{
			TEffectSplineCreateOption.IEffectSplineEquidistantPointMode => IEffectSplineEquidistantPointModeVerify.Verify(verifier, tablePos), 
			TEffectSplineCreateOption.IEffectSplineWholeLineMode => IEffectSplineWholeLineModeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
