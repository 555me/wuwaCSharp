using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public static class IRefSource_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRefSource_Union)typeId switch
		{
			IRefSource_Union.IRefSource => IRefSourceVerify.Verify(verifier, tablePos), 
			IRefSource_Union.IAwakeEntityRefSource => IAwakeEntityRefSourceVerify.Verify(verifier, tablePos), 
			IRefSource_Union.IDestroyEntityRefSource => IDestroyEntityRefSourceVerify.Verify(verifier, tablePos), 
			IRefSource_Union.IManualOccupationRefSource => IManualOccupationRefSourceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
