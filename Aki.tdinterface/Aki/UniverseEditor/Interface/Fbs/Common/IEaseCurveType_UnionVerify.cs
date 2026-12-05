using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IEaseCurveType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEaseCurveType_Union)typeId switch
		{
			IEaseCurveType_Union.IEaseCurveType => IEaseCurveTypeVerify.Verify(verifier, tablePos), 
			IEaseCurveType_Union.IEaseCurvePreset => IEaseCurvePresetVerify.Verify(verifier, tablePos), 
			IEaseCurveType_Union.IEaseCurveCustom => IEaseCurveCustomVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
