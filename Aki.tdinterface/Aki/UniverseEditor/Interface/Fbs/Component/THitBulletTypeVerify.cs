using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class THitBulletTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (THitBulletType)typeId switch
		{
			THitBulletType.IHitBulletTypeAllCharacterAttack => IHitBulletTypeAllCharacterAttackVerify.Verify(verifier, tablePos), 
			THitBulletType.IHitBulletTypeCrystalAttack => IHitBulletTypeCrystalAttackVerify.Verify(verifier, tablePos), 
			THitBulletType.IHitBulletTypeFixedBulletId => IHitBulletTypeFixedBulletIdVerify.Verify(verifier, tablePos), 
			THitBulletType.IHitBulletTypeOnlyDropAttack => IHitBulletTypeOnlyDropAttackVerify.Verify(verifier, tablePos), 
			THitBulletType.IHitBulletTypePlayerAttack => IHitBulletTypePlayerAttackVerify.Verify(verifier, tablePos), 
			THitBulletType.IHitBulletTypePlayerOrThrenodianAttack => IHitBulletTypePlayerOrThrenodianAttackVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
