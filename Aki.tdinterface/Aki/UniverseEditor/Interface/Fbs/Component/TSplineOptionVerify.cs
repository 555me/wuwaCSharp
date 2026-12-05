using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TSplineOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSplineOption)typeId switch
		{
			TSplineOption.IAirPassageSpline => IAirPassageSplineVerify.Verify(verifier, tablePos), 
			TSplineOption.IButterflySpline => IButterflySplineVerify.Verify(verifier, tablePos), 
			TSplineOption.ICommonSpline => ICommonSplineVerify.Verify(verifier, tablePos), 
			TSplineOption.IContinuesVariableSpeedMovementSpline => IContinuesVariableSpeedMovementSplineVerify.Verify(verifier, tablePos), 
			TSplineOption.IEffectSpline => IEffectSplineVerify.Verify(verifier, tablePos), 
			TSplineOption.ILevelAISpline => ILevelAISplineVerify.Verify(verifier, tablePos), 
			TSplineOption.IMotorSlideSpline => IMotorSlideSplineVerify.Verify(verifier, tablePos), 
			TSplineOption.IParkourSpline => IParkourSplineVerify.Verify(verifier, tablePos), 
			TSplineOption.IPatrolSpline => IPatrolSplineVerify.Verify(verifier, tablePos), 
			TSplineOption.IRangeSpline => IRangeSplineVerify.Verify(verifier, tablePos), 
			TSplineOption.ISwordRiderRailSpline => ISwordRiderRailSplineVerify.Verify(verifier, tablePos), 
			TSplineOption.ITimePatrolSpline => ITimePatrolSplineVerify.Verify(verifier, tablePos), 
			TSplineOption.IWaySpline => IWaySplineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
