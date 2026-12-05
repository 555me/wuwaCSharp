using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IFollowDecorationConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFollowDecorationConfig_Union)typeId switch
		{
			IFollowDecorationConfig_Union.IFollowDecorationConfig => IFollowDecorationConfigVerify.Verify(verifier, tablePos), 
			IFollowDecorationConfig_Union.IFollowDecorationChairConfig => IFollowDecorationChairConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
