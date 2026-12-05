using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IFrequencyPaintLineBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFrequencyPaintLineBase_Union)typeId switch
		{
			IFrequencyPaintLineBase_Union.IFrequencyPaintLineBase => IFrequencyPaintLineBaseVerify.Verify(verifier, tablePos), 
			IFrequencyPaintLineBase_Union.IFrequencyPaintStraightLine => IFrequencyPaintStraightLineVerify.Verify(verifier, tablePos), 
			IFrequencyPaintLineBase_Union.IFrequencyPaintConnectLine => IFrequencyPaintConnectLineVerify.Verify(verifier, tablePos), 
			IFrequencyPaintLineBase_Union.IFrequencyPaintEncloseLine => IFrequencyPaintEncloseLineVerify.Verify(verifier, tablePos), 
			IFrequencyPaintLineBase_Union.IFrequencyPaintStrokeLine => IFrequencyPaintStrokeLineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
