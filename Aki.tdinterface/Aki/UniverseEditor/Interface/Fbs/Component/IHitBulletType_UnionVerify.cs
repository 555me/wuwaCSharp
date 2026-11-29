using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IHitBulletType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IHitBulletType_Union)typeId switch
		{
			IHitBulletType_Union.IHitBulletType => IHitBulletTypeVerify.Verify(verifier, tablePos), 
			IHitBulletType_Union.IHitBulletTypeOnlyDropAttack => IHitBulletTypeOnlyDropAttackVerify.Verify(verifier, tablePos), 
			IHitBulletType_Union.IHitBulletTypeCrystalAttack => IHitBulletTypeCrystalAttackVerify.Verify(verifier, tablePos), 
			IHitBulletType_Union.IHitBulletTypeFixedBulletId => IHitBulletTypeFixedBulletIdVerify.Verify(verifier, tablePos), 
			IHitBulletType_Union.IHitBulletTypePlayerAttack => IHitBulletTypePlayerAttackVerify.Verify(verifier, tablePos), 
			IHitBulletType_Union.IHitBulletTypeAllCharacterAttack => IHitBulletTypeAllCharacterAttackVerify.Verify(verifier, tablePos), 
			IHitBulletType_Union.IHitBulletTypePlayerOrThrenodianAttack => IHitBulletTypePlayerOrThrenodianAttackVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
