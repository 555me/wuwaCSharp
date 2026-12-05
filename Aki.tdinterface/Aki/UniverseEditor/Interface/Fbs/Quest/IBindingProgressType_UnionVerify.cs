using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IBindingProgressType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBindingProgressType_Union)typeId switch
		{
			IBindingProgressType_Union.IBindingProgressType => IBindingProgressTypeVerify.Verify(verifier, tablePos), 
			IBindingProgressType_Union.IPlayerHavingItemCount => IPlayerHavingItemCountVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
