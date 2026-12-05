using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IOutAreaBorderType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IOutAreaBorderType_Union)typeId switch
		{
			IOutAreaBorderType_Union.IOutAreaBorderType => IOutAreaBorderTypeVerify.Verify(verifier, tablePos), 
			IOutAreaBorderType_Union.IOutAreaBorderTimerConfig => IOutAreaBorderTimerConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
