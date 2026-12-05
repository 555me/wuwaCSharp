using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TPathLineFacingConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPathLineFacingConfig)typeId switch
		{
			TPathLineFacingConfig.IPathLineFacingCurrentDirection => IPathLineFacingCurrentDirectionVerify.Verify(verifier, tablePos), 
			TPathLineFacingConfig.IPathLineFacingCustomDirection => IPathLineFacingCustomDirectionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
