using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TStreamingSourceConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TStreamingSourceConfig)typeId switch
		{
			TStreamingSourceConfig.IConditionalStreamingSource => IConditionalStreamingSourceVerify.Verify(verifier, tablePos), 
			TStreamingSourceConfig.IFixedStreamingSource => IFixedStreamingSourceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
