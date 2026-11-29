using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IItemGetUiConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IItemGetUiConfigBase_Union)typeId switch
		{
			IItemGetUiConfigBase_Union.IItemGetUiConfigBase => IItemGetUiConfigBaseVerify.Verify(verifier, tablePos), 
			IItemGetUiConfigBase_Union.IItemGetUiConfigSpecialQuest => IItemGetUiConfigSpecialQuestVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
