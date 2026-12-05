using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TFlowDefineNpcGroupPerformTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFlowDefineNpcGroupPerformType)typeId switch
		{
			TFlowDefineNpcGroupPerformType.IFlowDefineNpcCancelMotorcycleSharingPerform => IFlowDefineNpcCancelMotorcycleSharingPerformVerify.Verify(verifier, tablePos), 
			TFlowDefineNpcGroupPerformType.IFlowDefineNpcCancelSupportedWalkingPerform => IFlowDefineNpcCancelSupportedWalkingPerformVerify.Verify(verifier, tablePos), 
			TFlowDefineNpcGroupPerformType.IFlowDefineNpcHandInHandPerform => IFlowDefineNpcHandInHandPerformVerify.Verify(verifier, tablePos), 
			TFlowDefineNpcGroupPerformType.IFlowDefineNpcMotorcycleSharingPerform => IFlowDefineNpcMotorcycleSharingPerformVerify.Verify(verifier, tablePos), 
			TFlowDefineNpcGroupPerformType.IFlowDefineNpcSupportedWalkingPerform => IFlowDefineNpcSupportedWalkingPerformVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
