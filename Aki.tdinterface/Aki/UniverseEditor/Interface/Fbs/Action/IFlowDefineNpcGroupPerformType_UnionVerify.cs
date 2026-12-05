using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IFlowDefineNpcGroupPerformType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFlowDefineNpcGroupPerformType_Union)typeId switch
		{
			IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcGroupPerformType => IFlowDefineNpcGroupPerformTypeVerify.Verify(verifier, tablePos), 
			IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcHandInHandPerform => IFlowDefineNpcHandInHandPerformVerify.Verify(verifier, tablePos), 
			IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcMotorcycleSharingPerform => IFlowDefineNpcMotorcycleSharingPerformVerify.Verify(verifier, tablePos), 
			IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcCancelMotorcycleSharingPerform => IFlowDefineNpcCancelMotorcycleSharingPerformVerify.Verify(verifier, tablePos), 
			IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcSupportedWalkingPerform => IFlowDefineNpcSupportedWalkingPerformVerify.Verify(verifier, tablePos), 
			IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcCancelSupportedWalkingPerform => IFlowDefineNpcCancelSupportedWalkingPerformVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
