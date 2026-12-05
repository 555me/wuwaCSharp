using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IOutAreaBorderTipType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IOutAreaBorderTipType_Union)typeId switch
		{
			IOutAreaBorderTipType_Union.IOutAreaBorderTipType => IOutAreaBorderTipTypeVerify.Verify(verifier, tablePos), 
			IOutAreaBorderTipType_Union.IOutAreaBorderDownTimeTextTip => IOutAreaBorderDownTimeTextTipVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
