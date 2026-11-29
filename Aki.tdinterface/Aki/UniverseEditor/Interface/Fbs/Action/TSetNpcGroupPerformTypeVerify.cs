using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSetNpcGroupPerformTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSetNpcGroupPerformType)typeId switch
		{
			TSetNpcGroupPerformType.ISetNpcHandInHandPerform => ISetNpcHandInHandPerformVerify.Verify(verifier, tablePos), 
			TSetNpcGroupPerformType.ISetNpcHighFivePerform => ISetNpcHighFivePerformVerify.Verify(verifier, tablePos), 
			TSetNpcGroupPerformType.ISetNpcHuggingBearPerform => ISetNpcHuggingBearPerformVerify.Verify(verifier, tablePos), 
			TSetNpcGroupPerformType.ISetNpcSequencePerform => ISetNpcSequencePerformVerify.Verify(verifier, tablePos), 
			TSetNpcGroupPerformType.ISetNpcSupportedWalkingPerform => ISetNpcSupportedWalkingPerformVerify.Verify(verifier, tablePos), 
			TSetNpcGroupPerformType.ISetNpcTwoPersonPerform => ISetNpcTwoPersonPerformVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
