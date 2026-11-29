using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IColorStrategyOfSplineEffectType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IColorStrategyOfSplineEffectType_Union)typeId switch
		{
			IColorStrategyOfSplineEffectType_Union.IColorStrategyOfSplineEffectType => IColorStrategyOfSplineEffectTypeVerify.Verify(verifier, tablePos), 
			IColorStrategyOfSplineEffectType_Union.IColorChangeStrategyOfRGB => IColorChangeStrategyOfRGBVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
