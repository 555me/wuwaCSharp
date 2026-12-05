using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TElementalRangeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TElementalRange)typeId switch
		{
			TElementalRange.IBaseShapeElementalRange => IBaseShapeElementalRangeVerify.Verify(verifier, tablePos), 
			TElementalRange.ITransportBoxElementalRange => ITransportBoxElementalRangeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
