using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class TEaseCurveTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEaseCurveType)typeId switch
		{
			TEaseCurveType.IEaseCurveCustom => IEaseCurveCustomVerify.Verify(verifier, tablePos), 
			TEaseCurveType.IEaseCurvePreset => IEaseCurvePresetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
