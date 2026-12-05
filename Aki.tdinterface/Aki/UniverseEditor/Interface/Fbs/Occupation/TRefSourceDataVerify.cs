using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public static class TRefSourceDataVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRefSourceData)typeId switch
		{
			TRefSourceData.IAwakeEntityRefSource => IAwakeEntityRefSourceVerify.Verify(verifier, tablePos), 
			TRefSourceData.IDestroyEntityRefSource => IDestroyEntityRefSourceVerify.Verify(verifier, tablePos), 
			TRefSourceData.IManualOccupationRefSource => IManualOccupationRefSourceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
