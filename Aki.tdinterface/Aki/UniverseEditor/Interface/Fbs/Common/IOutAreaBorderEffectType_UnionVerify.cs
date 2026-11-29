using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IOutAreaBorderEffectType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IOutAreaBorderEffectType_Union)typeId switch
		{
			IOutAreaBorderEffectType_Union.IOutAreaBorderEffectType => IOutAreaBorderEffectTypeVerify.Verify(verifier, tablePos), 
			IOutAreaBorderEffectType_Union.IOutAreaBorderBuffEffect => IOutAreaBorderBuffEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
