using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class TTwoDimensionLevelVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTwoDimensionLevel)typeId switch
		{
			TTwoDimensionLevel.IDangoBrawlLevel => IDangoBrawlLevelVerify.Verify(verifier, tablePos), 
			TTwoDimensionLevel.IMarbleLevel => IMarbleLevelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
