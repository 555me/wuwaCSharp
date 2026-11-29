using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDeliverItemProbeCollectibleViewStyle_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDeliverItemProbeCollectibleViewStyle_Union)typeId switch
		{
			IDeliverItemProbeCollectibleViewStyle_Union.IDeliverItemProbeCollectibleViewStyle => IDeliverItemProbeCollectibleViewStyleVerify.Verify(verifier, tablePos), 
			IDeliverItemProbeCollectibleViewStyle_Union.IHandInItemViewStyle => IHandInItemViewStyleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
