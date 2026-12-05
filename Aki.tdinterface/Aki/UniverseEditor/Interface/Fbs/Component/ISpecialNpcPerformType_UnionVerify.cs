using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISpecialNpcPerformType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISpecialNpcPerformType_Union)typeId switch
		{
			ISpecialNpcPerformType_Union.ISpecialNpcPerformType => ISpecialNpcPerformTypeVerify.Verify(verifier, tablePos), 
			ISpecialNpcPerformType_Union.IBaseRoleNpcPerform => IBaseRoleNpcPerformVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
