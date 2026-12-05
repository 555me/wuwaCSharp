using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IModifyActorMaterialParamBySplineProgressConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IModifyActorMaterialParamBySplineProgressConfig_Union)typeId switch
		{
			IModifyActorMaterialParamBySplineProgressConfig_Union.IModifyActorMaterialParamBySplineProgressConfig => IModifyActorMaterialParamBySplineProgressConfigVerify.Verify(verifier, tablePos), 
			IModifyActorMaterialParamBySplineProgressConfig_Union.IModifyActorMaterialParamBySplineProgressEnterSpline => IModifyActorMaterialParamBySplineProgressEnterSplineVerify.Verify(verifier, tablePos), 
			IModifyActorMaterialParamBySplineProgressConfig_Union.IModifyActorMaterialParamBySplineProgressExitSpline => IModifyActorMaterialParamBySplineProgressExitSplineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
