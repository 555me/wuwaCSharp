using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISplineType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISplineType_Union)typeId switch
		{
			ISplineType_Union.ISplineType => ISplineTypeVerify.Verify(verifier, tablePos), 
			ISplineType_Union.ICommonSpline => ICommonSplineVerify.Verify(verifier, tablePos), 
			ISplineType_Union.IParkourSpline => IParkourSplineVerify.Verify(verifier, tablePos), 
			ISplineType_Union.IButterflySpline => IButterflySplineVerify.Verify(verifier, tablePos), 
			ISplineType_Union.IEffectSpline => IEffectSplineVerify.Verify(verifier, tablePos), 
			ISplineType_Union.IPatrolSpline => IPatrolSplineVerify.Verify(verifier, tablePos), 
			ISplineType_Union.ILevelAISpline => ILevelAISplineVerify.Verify(verifier, tablePos), 
			ISplineType_Union.IAirPassageSpline => IAirPassageSplineVerify.Verify(verifier, tablePos), 
			ISplineType_Union.IContinuesVariableSpeedMovementSpline => IContinuesVariableSpeedMovementSplineVerify.Verify(verifier, tablePos), 
			ISplineType_Union.ITimePatrolSpline => ITimePatrolSplineVerify.Verify(verifier, tablePos), 
			ISplineType_Union.IRangeSpline => IRangeSplineVerify.Verify(verifier, tablePos), 
			ISplineType_Union.IWaySpline => IWaySplineVerify.Verify(verifier, tablePos), 
			ISplineType_Union.IMotorSlideSpline => IMotorSlideSplineVerify.Verify(verifier, tablePos), 
			ISplineType_Union.ISwordRiderRailSpline => ISwordRiderRailSplineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
