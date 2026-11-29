using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TModifyActorMaterialParamBySplineProgressTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TModifyActorMaterialParamBySplineProgressTarget)typeId switch
		{
			TModifyActorMaterialParamBySplineProgressTarget.IModifyActorMaterialParamByEntitySplineProgress => IModifyActorMaterialParamByEntitySplineProgressVerify.Verify(verifier, tablePos), 
			TModifyActorMaterialParamBySplineProgressTarget.IModifyActorMaterialParamByPlayerSplineProgress => IModifyActorMaterialParamByPlayerSplineProgressVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
