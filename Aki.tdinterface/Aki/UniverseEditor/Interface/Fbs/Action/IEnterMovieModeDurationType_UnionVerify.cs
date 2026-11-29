using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IEnterMovieModeDurationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEnterMovieModeDurationType_Union)typeId switch
		{
			IEnterMovieModeDurationType_Union.IEnterMovieModeDurationType => IEnterMovieModeDurationTypeVerify.Verify(verifier, tablePos), 
			IEnterMovieModeDurationType_Union.IWaitMovieModeBorderAnimFinished => IWaitMovieModeBorderAnimFinishedVerify.Verify(verifier, tablePos), 
			IEnterMovieModeDurationType_Union.IWaitMovieModeFixedTime => IWaitMovieModeFixedTimeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
