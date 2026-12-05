using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IRefreshContent_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRefreshContent_Union)typeId switch
		{
			IRefreshContent_Union.IRefreshContent => IRefreshContentVerify.Verify(verifier, tablePos), 
			IRefreshContent_Union.IAllRefreshContent => IAllRefreshContentVerify.Verify(verifier, tablePos), 
			IRefreshContent_Union.IRandomEntityRefreshContent => IRandomEntityRefreshContentVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
