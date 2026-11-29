using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IFillType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFillType_Union)typeId switch
		{
			IFillType_Union.IFillType => IFillTypeVerify.Verify(verifier, tablePos), 
			IFillType_Union.IFixedFill => IFixedFillVerify.Verify(verifier, tablePos), 
			IFillType_Union.IDirectionFill => IDirectionFillVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
