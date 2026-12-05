using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TEnterMovieCameraTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEnterMovieCameraType)typeId switch
		{
			TEnterMovieCameraType.IEnterCommonMovieCamera => IEnterCommonMovieCameraVerify.Verify(verifier, tablePos), 
			TEnterMovieCameraType.IEnterRandomMovieCamera => IEnterRandomMovieCameraVerify.Verify(verifier, tablePos), 
			TEnterMovieCameraType.IEnterSpecMovieCamera => IEnterSpecMovieCameraVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
