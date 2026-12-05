using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IModifyActorMaterialParamBySplineProgressTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IModifyActorMaterialParamBySplineProgressTarget_Union)typeId switch
		{
			IModifyActorMaterialParamBySplineProgressTarget_Union.IModifyActorMaterialParamBySplineProgressTarget => IModifyActorMaterialParamBySplineProgressTargetVerify.Verify(verifier, tablePos), 
			IModifyActorMaterialParamBySplineProgressTarget_Union.IModifyActorMaterialParamByPlayerSplineProgress => IModifyActorMaterialParamByPlayerSplineProgressVerify.Verify(verifier, tablePos), 
			IModifyActorMaterialParamBySplineProgressTarget_Union.IModifyActorMaterialParamByEntitySplineProgress => IModifyActorMaterialParamByEntitySplineProgressVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
