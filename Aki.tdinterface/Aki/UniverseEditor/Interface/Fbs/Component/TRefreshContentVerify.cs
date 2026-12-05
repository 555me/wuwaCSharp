using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TRefreshContentVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRefreshContent)typeId switch
		{
			TRefreshContent.IAllRefreshContent => IAllRefreshContentVerify.Verify(verifier, tablePos), 
			TRefreshContent.IRandomEntityRefreshContent => IRandomEntityRefreshContentVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
