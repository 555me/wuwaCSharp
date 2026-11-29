using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TFrequencyPaintLineOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFrequencyPaintLineOption)typeId switch
		{
			TFrequencyPaintLineOption.IFrequencyPaintConnectLine => IFrequencyPaintConnectLineVerify.Verify(verifier, tablePos), 
			TFrequencyPaintLineOption.IFrequencyPaintEncloseLine => IFrequencyPaintEncloseLineVerify.Verify(verifier, tablePos), 
			TFrequencyPaintLineOption.IFrequencyPaintStraightLine => IFrequencyPaintStraightLineVerify.Verify(verifier, tablePos), 
			TFrequencyPaintLineOption.IFrequencyPaintStrokeLine => IFrequencyPaintStrokeLineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
