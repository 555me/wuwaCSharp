using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TFillConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFillConfig)typeId switch
		{
			TFillConfig.IDirectionFill => IDirectionFillVerify.Verify(verifier, tablePos), 
			TFillConfig.IFixedFill => IFixedFillVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
