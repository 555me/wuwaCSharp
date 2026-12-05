using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IElementalRangeTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IElementalRangeTypeBase_Union)typeId switch
		{
			IElementalRangeTypeBase_Union.IElementalRangeTypeBase => IElementalRangeTypeBaseVerify.Verify(verifier, tablePos), 
			IElementalRangeTypeBase_Union.IBaseShapeElementalRange => IBaseShapeElementalRangeVerify.Verify(verifier, tablePos), 
			IElementalRangeTypeBase_Union.ITransportBoxElementalRange => ITransportBoxElementalRangeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
