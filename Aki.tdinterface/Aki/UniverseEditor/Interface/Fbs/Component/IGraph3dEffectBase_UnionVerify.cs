using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IGraph3dEffectBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGraph3dEffectBase_Union)typeId switch
		{
			IGraph3dEffectBase_Union.IGraph3dEffectBase => IGraph3dEffectBaseVerify.Verify(verifier, tablePos), 
			IGraph3dEffectBase_Union.IFireBoxFishEffect => IFireBoxFishEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
