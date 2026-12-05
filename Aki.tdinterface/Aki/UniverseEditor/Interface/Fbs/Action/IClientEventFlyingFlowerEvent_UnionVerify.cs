using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IClientEventFlyingFlowerEvent_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IClientEventFlyingFlowerEvent_Union)typeId switch
		{
			IClientEventFlyingFlowerEvent_Union.IClientEventFlyingFlowerEvent => IClientEventFlyingFlowerEventVerify.Verify(verifier, tablePos), 
			IClientEventFlyingFlowerEvent_Union.IClientEventFlyingFlowerUpdateSubtitle => IClientEventFlyingFlowerUpdateSubtitleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
