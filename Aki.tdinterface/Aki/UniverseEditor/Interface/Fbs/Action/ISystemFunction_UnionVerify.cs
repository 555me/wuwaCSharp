using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISystemFunction_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISystemFunction_Union)typeId switch
		{
			ISystemFunction_Union.ISystemFunction => ISystemFunctionVerify.Verify(verifier, tablePos), 
			ISystemFunction_Union.IBuyGoods => IBuyGoodsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
