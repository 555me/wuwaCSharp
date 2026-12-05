using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public static class TTipsActorParamVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTipsActorParam)typeId switch
		{
			TTipsActorParam.IBottomAlignSemiBoxTipsActor => IBottomAlignSemiBoxTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.IBoxTipsActor => IBoxTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.IConeTipsActor => IConeTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.ICylinderSectorTipsActor => ICylinderSectorTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.ICylinderTipsActor => ICylinderTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.IGraphLineTipsActor => IGraphLineTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.IGraphPointTipsActor => IGraphPointTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.IHollowCylinderTipsActor => IHollowCylinderTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.IHollowSphereTipsActor => IHollowSphereTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.ILaserTipsActor => ILaserTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.INoiseBubbleTipsActor => INoiseBubbleTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.ISectorTipsActor => ISectorTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.ISphereTipsActor => ISphereTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.ISplineEffectTipsActor => ISplineEffectTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.ISplineTipsActor => ISplineTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.ISpotlightTipsActor => ISpotlightTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.ITargetPointTipsActor => ITargetPointTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.ITrackTipsActor => ITrackTipsActorVerify.Verify(verifier, tablePos), 
			TTipsActorParam.ITurntableConnectorTipsActor => ITurntableConnectorTipsActorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
