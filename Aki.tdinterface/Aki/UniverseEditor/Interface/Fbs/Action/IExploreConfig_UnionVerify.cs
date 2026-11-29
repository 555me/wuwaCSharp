using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IExploreConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IExploreConfig_Union)typeId switch
		{
			IExploreConfig_Union.IExploreConfig => IExploreConfigVerify.Verify(verifier, tablePos), 
			IExploreConfig_Union.ITeleControlConfig => ITeleControlConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
