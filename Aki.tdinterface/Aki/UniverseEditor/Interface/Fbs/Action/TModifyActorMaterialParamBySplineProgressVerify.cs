using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TModifyActorMaterialParamBySplineProgressVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TModifyActorMaterialParamBySplineProgress)typeId switch
		{
			TModifyActorMaterialParamBySplineProgress.IModifyActorMaterialParamBySplineProgressEnterSpline => IModifyActorMaterialParamBySplineProgressEnterSplineVerify.Verify(verifier, tablePos), 
			TModifyActorMaterialParamBySplineProgress.IModifyActorMaterialParamBySplineProgressExitSpline => IModifyActorMaterialParamBySplineProgressExitSplineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
