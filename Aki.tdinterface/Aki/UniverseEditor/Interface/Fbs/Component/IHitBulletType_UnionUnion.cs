using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitBulletType_UnionUnion
{
	public IHitBulletType_Union Type { get; set; }

	public object Value { get; set; }

	public IHitBulletType_UnionUnion()
	{
		Type = IHitBulletType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHitBulletTypeT AsIHitBulletType()
	{
		return As<IHitBulletTypeT>();
	}

	public static IHitBulletType_UnionUnion FromIHitBulletType(IHitBulletTypeT _ihitbullettype)
	{
		return new IHitBulletType_UnionUnion
		{
			Type = IHitBulletType_Union.IHitBulletType,
			Value = _ihitbullettype
		};
	}

	public IHitBulletTypeOnlyDropAttackT AsIHitBulletTypeOnlyDropAttack()
	{
		return As<IHitBulletTypeOnlyDropAttackT>();
	}

	public static IHitBulletType_UnionUnion FromIHitBulletTypeOnlyDropAttack(IHitBulletTypeOnlyDropAttackT _ihitbullettypeonlydropattack)
	{
		return new IHitBulletType_UnionUnion
		{
			Type = IHitBulletType_Union.IHitBulletTypeOnlyDropAttack,
			Value = _ihitbullettypeonlydropattack
		};
	}

	public IHitBulletTypeCrystalAttackT AsIHitBulletTypeCrystalAttack()
	{
		return As<IHitBulletTypeCrystalAttackT>();
	}

	public static IHitBulletType_UnionUnion FromIHitBulletTypeCrystalAttack(IHitBulletTypeCrystalAttackT _ihitbullettypecrystalattack)
	{
		return new IHitBulletType_UnionUnion
		{
			Type = IHitBulletType_Union.IHitBulletTypeCrystalAttack,
			Value = _ihitbullettypecrystalattack
		};
	}

	public IHitBulletTypeFixedBulletIdT AsIHitBulletTypeFixedBulletId()
	{
		return As<IHitBulletTypeFixedBulletIdT>();
	}

	public static IHitBulletType_UnionUnion FromIHitBulletTypeFixedBulletId(IHitBulletTypeFixedBulletIdT _ihitbullettypefixedbulletid)
	{
		return new IHitBulletType_UnionUnion
		{
			Type = IHitBulletType_Union.IHitBulletTypeFixedBulletId,
			Value = _ihitbullettypefixedbulletid
		};
	}

	public IHitBulletTypePlayerAttackT AsIHitBulletTypePlayerAttack()
	{
		return As<IHitBulletTypePlayerAttackT>();
	}

	public static IHitBulletType_UnionUnion FromIHitBulletTypePlayerAttack(IHitBulletTypePlayerAttackT _ihitbullettypeplayerattack)
	{
		return new IHitBulletType_UnionUnion
		{
			Type = IHitBulletType_Union.IHitBulletTypePlayerAttack,
			Value = _ihitbullettypeplayerattack
		};
	}

	public IHitBulletTypeAllCharacterAttackT AsIHitBulletTypeAllCharacterAttack()
	{
		return As<IHitBulletTypeAllCharacterAttackT>();
	}

	public static IHitBulletType_UnionUnion FromIHitBulletTypeAllCharacterAttack(IHitBulletTypeAllCharacterAttackT _ihitbullettypeallcharacterattack)
	{
		return new IHitBulletType_UnionUnion
		{
			Type = IHitBulletType_Union.IHitBulletTypeAllCharacterAttack,
			Value = _ihitbullettypeallcharacterattack
		};
	}

	public IHitBulletTypePlayerOrThrenodianAttackT AsIHitBulletTypePlayerOrThrenodianAttack()
	{
		return As<IHitBulletTypePlayerOrThrenodianAttackT>();
	}

	public static IHitBulletType_UnionUnion FromIHitBulletTypePlayerOrThrenodianAttack(IHitBulletTypePlayerOrThrenodianAttackT _ihitbullettypeplayerorthrenodianattack)
	{
		return new IHitBulletType_UnionUnion
		{
			Type = IHitBulletType_Union.IHitBulletTypePlayerOrThrenodianAttack,
			Value = _ihitbullettypeplayerorthrenodianattack
		};
	}

	public static int Pack(FlatBufferBuilder builder, IHitBulletType_UnionUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IHitBulletType_Union.IHitBulletType => IHitBulletType.Pack(builder, _o.AsIHitBulletType()).Value, 
			IHitBulletType_Union.IHitBulletTypeOnlyDropAttack => IHitBulletTypeOnlyDropAttack.Pack(builder, _o.AsIHitBulletTypeOnlyDropAttack()).Value, 
			IHitBulletType_Union.IHitBulletTypeCrystalAttack => IHitBulletTypeCrystalAttack.Pack(builder, _o.AsIHitBulletTypeCrystalAttack()).Value, 
			IHitBulletType_Union.IHitBulletTypeFixedBulletId => IHitBulletTypeFixedBulletId.Pack(builder, _o.AsIHitBulletTypeFixedBulletId()).Value, 
			IHitBulletType_Union.IHitBulletTypePlayerAttack => IHitBulletTypePlayerAttack.Pack(builder, _o.AsIHitBulletTypePlayerAttack()).Value, 
			IHitBulletType_Union.IHitBulletTypeAllCharacterAttack => IHitBulletTypeAllCharacterAttack.Pack(builder, _o.AsIHitBulletTypeAllCharacterAttack()).Value, 
			IHitBulletType_Union.IHitBulletTypePlayerOrThrenodianAttack => IHitBulletTypePlayerOrThrenodianAttack.Pack(builder, _o.AsIHitBulletTypePlayerOrThrenodianAttack()).Value, 
			_ => 0, 
		};
	}
}
