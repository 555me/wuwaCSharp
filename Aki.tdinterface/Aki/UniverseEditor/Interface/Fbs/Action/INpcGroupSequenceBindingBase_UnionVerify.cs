using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class INpcGroupSequenceBindingBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INpcGroupSequenceBindingBase_Union)typeId switch
		{
			INpcGroupSequenceBindingBase_Union.INpcGroupSequenceBindingBase => INpcGroupSequenceBindingBaseVerify.Verify(verifier, tablePos), 
			INpcGroupSequenceBindingBase_Union.INpcGroupSequenceStaticEntityBinding => INpcGroupSequenceStaticEntityBindingVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
