using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class THitBulletTypeUnion
{
	public THitBulletType Type { get; set; }

	public object Value { get; set; }

	public THitBulletTypeUnion()
	{
		Type = THitBulletType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHitBulletTypeAllCharacterAttackT AsIHitBulletTypeAllCharacterAttack()
	{
		return As<IHitBulletTypeAllCharacterAttackT>();
	}

	public static THitBulletTypeUnion FromIHitBulletTypeAllCharacterAttack(IHitBulletTypeAllCharacterAttackT _ihitbullettypeallcharacterattack)
	{
		return new THitBulletTypeUnion
		{
			Type = THitBulletType.IHitBulletTypeAllCharacterAttack,
			Value = _ihitbullettypeallcharacterattack
		};
	}

	public IHitBulletTypeCrystalAttackT AsIHitBulletTypeCrystalAttack()
	{
		return As<IHitBulletTypeCrystalAttackT>();
	}

	public static THitBulletTypeUnion FromIHitBulletTypeCrystalAttack(IHitBulletTypeCrystalAttackT _ihitbullettypecrystalattack)
	{
		return new THitBulletTypeUnion
		{
			Type = THitBulletType.IHitBulletTypeCrystalAttack,
			Value = _ihitbullettypecrystalattack
		};
	}

	public IHitBulletTypeFixedBulletIdT AsIHitBulletTypeFixedBulletId()
	{
		return As<IHitBulletTypeFixedBulletIdT>();
	}

	public static THitBulletTypeUnion FromIHitBulletTypeFixedBulletId(IHitBulletTypeFixedBulletIdT _ihitbullettypefixedbulletid)
	{
		return new THitBulletTypeUnion
		{
			Type = THitBulletType.IHitBulletTypeFixedBulletId,
			Value = _ihitbullettypefixedbulletid
		};
	}

	public IHitBulletTypeOnlyDropAttackT AsIHitBulletTypeOnlyDropAttack()
	{
		return As<IHitBulletTypeOnlyDropAttackT>();
	}

	public static THitBulletTypeUnion FromIHitBulletTypeOnlyDropAttack(IHitBulletTypeOnlyDropAttackT _ihitbullettypeonlydropattack)
	{
		return new THitBulletTypeUnion
		{
			Type = THitBulletType.IHitBulletTypeOnlyDropAttack,
			Value = _ihitbullettypeonlydropattack
		};
	}

	public IHitBulletTypePlayerAttackT AsIHitBulletTypePlayerAttack()
	{
		return As<IHitBulletTypePlayerAttackT>();
	}

	public static THitBulletTypeUnion FromIHitBulletTypePlayerAttack(IHitBulletTypePlayerAttackT _ihitbullettypeplayerattack)
	{
		return new THitBulletTypeUnion
		{
			Type = THitBulletType.IHitBulletTypePlayerAttack,
			Value = _ihitbullettypeplayerattack
		};
	}

	public IHitBulletTypePlayerOrThrenodianAttackT AsIHitBulletTypePlayerOrThrenodianAttack()
	{
		return As<IHitBulletTypePlayerOrThrenodianAttackT>();
	}

	public static THitBulletTypeUnion FromIHitBulletTypePlayerOrThrenodianAttack(IHitBulletTypePlayerOrThrenodianAttackT _ihitbullettypeplayerorthrenodianattack)
	{
		return new THitBulletTypeUnion
		{
			Type = THitBulletType.IHitBulletTypePlayerOrThrenodianAttack,
			Value = _ihitbullettypeplayerorthrenodianattack
		};
	}

	public static int Pack(FlatBufferBuilder builder, THitBulletTypeUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			THitBulletType.IHitBulletTypeAllCharacterAttack => IHitBulletTypeAllCharacterAttack.Pack(builder, _o.AsIHitBulletTypeAllCharacterAttack()).Value, 
			THitBulletType.IHitBulletTypeCrystalAttack => IHitBulletTypeCrystalAttack.Pack(builder, _o.AsIHitBulletTypeCrystalAttack()).Value, 
			THitBulletType.IHitBulletTypeFixedBulletId => IHitBulletTypeFixedBulletId.Pack(builder, _o.AsIHitBulletTypeFixedBulletId()).Value, 
			THitBulletType.IHitBulletTypeOnlyDropAttack => IHitBulletTypeOnlyDropAttack.Pack(builder, _o.AsIHitBulletTypeOnlyDropAttack()).Value, 
			THitBulletType.IHitBulletTypePlayerAttack => IHitBulletTypePlayerAttack.Pack(builder, _o.AsIHitBulletTypePlayerAttack()).Value, 
			THitBulletType.IHitBulletTypePlayerOrThrenodianAttack => IHitBulletTypePlayerOrThrenodianAttack.Pack(builder, _o.AsIHitBulletTypePlayerOrThrenodianAttack()).Value, 
			_ => 0, 
		};
	}
}
