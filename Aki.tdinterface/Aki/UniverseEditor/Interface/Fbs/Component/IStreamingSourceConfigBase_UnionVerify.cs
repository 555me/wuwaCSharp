using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IStreamingSourceConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IStreamingSourceConfigBase_Union)typeId switch
		{
			IStreamingSourceConfigBase_Union.IStreamingSourceConfigBase => IStreamingSourceConfigBaseVerify.Verify(verifier, tablePos), 
			IStreamingSourceConfigBase_Union.IFixedStreamingSource => IFixedStreamingSourceVerify.Verify(verifier, tablePos), 
			IStreamingSourceConfigBase_Union.IConditionalStreamingSource => IConditionalStreamingSourceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
