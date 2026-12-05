using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TTrampleTipOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTrampleTipOption)typeId switch
		{
			TTrampleTipOption.ICountDownTextTip => ICountDownTextTipVerify.Verify(verifier, tablePos), 
			TTrampleTipOption.IMechaTrackCountDownTip => IMechaTrackCountDownTipVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
