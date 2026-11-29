using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ICustomBulletLogic_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICustomBulletLogic_Union)typeId switch
		{
			ICustomBulletLogic_Union.ICustomBulletLogic => ICustomBulletLogicVerify.Verify(verifier, tablePos), 
			ICustomBulletLogic_Union.ITrafficBulletLogic => ITrafficBulletLogicVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
