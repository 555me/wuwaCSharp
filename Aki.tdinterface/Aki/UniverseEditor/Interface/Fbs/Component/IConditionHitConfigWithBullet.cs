using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConditionHitConfigWithBullet : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IConditionGroup? Conditions
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string State
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public THitBulletType HitBulletsType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return THitBulletType.NONE;
			}
			return (THitBulletType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConditionHitConfigWithBullet GetRootAsIConditionHitConfigWithBullet(ByteBuffer _bb)
	{
		return GetRootAsIConditionHitConfigWithBullet(_bb, default);
	}

	public static IConditionHitConfigWithBullet GetRootAsIConditionHitConfigWithBullet(ByteBuffer _bb, IConditionHitConfigWithBullet obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionHitConfigWithBullet __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? HitBullets<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHitBulletTypeAllCharacterAttack HitBulletsAsIHitBulletTypeAllCharacterAttack()
	{
		return this.HitBullets<IHitBulletTypeAllCharacterAttack>().Value;
	}

	public IHitBulletTypeCrystalAttack HitBulletsAsIHitBulletTypeCrystalAttack()
	{
		return this.HitBullets<IHitBulletTypeCrystalAttack>().Value;
	}

	public IHitBulletTypeFixedBulletId HitBulletsAsIHitBulletTypeFixedBulletId()
	{
		return this.HitBullets<IHitBulletTypeFixedBulletId>().Value;
	}

	public IHitBulletTypeOnlyDropAttack HitBulletsAsIHitBulletTypeOnlyDropAttack()
	{
		return this.HitBullets<IHitBulletTypeOnlyDropAttack>().Value;
	}

	public IHitBulletTypePlayerAttack HitBulletsAsIHitBulletTypePlayerAttack()
	{
		return this.HitBullets<IHitBulletTypePlayerAttack>().Value;
	}

	public IHitBulletTypePlayerOrThrenodianAttack HitBulletsAsIHitBulletTypePlayerOrThrenodianAttack()
	{
		return this.HitBullets<IHitBulletTypePlayerOrThrenodianAttack>().Value;
	}

	public static Offset<IConditionHitConfigWithBullet> CreateIConditionHitConfigWithBullet(FlatBufferBuilder builder, Offset<IConditionGroup> ConditionsOffset = default(Offset<IConditionGroup>), StringOffset StateOffset = default(StringOffset), THitBulletType HitBullets_type = THitBulletType.NONE, int HitBulletsOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddHitBullets(builder, HitBulletsOffset);
		AddState(builder, StateOffset);
		AddConditions(builder, ConditionsOffset);
		AddHitBulletsType(builder, HitBullets_type);
		return EndIConditionHitConfigWithBullet(builder);
	}

	public static void StartIConditionHitConfigWithBullet(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddConditions(FlatBufferBuilder builder, Offset<IConditionGroup> conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, conditionsOffset.Value, 0);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateOffset.Value, 0);
	}

	public static void AddHitBulletsType(FlatBufferBuilder builder, THitBulletType hitBulletsType)
	{
		builder.AddByte(2, (byte)hitBulletsType, (byte)0);
	}

	public static void AddHitBullets(FlatBufferBuilder builder, int hitBulletsOffset)
	{
		builder.AddOffset(3, hitBulletsOffset, 0);
	}

	public static Offset<IConditionHitConfigWithBullet> EndIConditionHitConfigWithBullet(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConditionHitConfigWithBullet>(builder.EndTable());
	}

	public IConditionHitConfigWithBulletT UnPack()
	{
		IConditionHitConfigWithBulletT conditionHitConfigWithBulletT = new IConditionHitConfigWithBulletT();
		UnPackTo(conditionHitConfigWithBulletT);
		return conditionHitConfigWithBulletT;
	}

	public void UnPackTo(IConditionHitConfigWithBulletT _o)
	{
		_o.Conditions = (Conditions.HasValue ? Conditions.Value.UnPack() : null);
		_o.State = State;
		_o.HitBullets = new THitBulletTypeUnion();
		_o.HitBullets.Type = HitBulletsType;
		switch (HitBulletsType)
		{
		case THitBulletType.IHitBulletTypeAllCharacterAttack:
			_o.HitBullets.Value = (this.HitBullets<IHitBulletTypeAllCharacterAttack>().HasValue ? this.HitBullets<IHitBulletTypeAllCharacterAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypeCrystalAttack:
			_o.HitBullets.Value = (this.HitBullets<IHitBulletTypeCrystalAttack>().HasValue ? this.HitBullets<IHitBulletTypeCrystalAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypeFixedBulletId:
			_o.HitBullets.Value = (this.HitBullets<IHitBulletTypeFixedBulletId>().HasValue ? this.HitBullets<IHitBulletTypeFixedBulletId>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypeOnlyDropAttack:
			_o.HitBullets.Value = (this.HitBullets<IHitBulletTypeOnlyDropAttack>().HasValue ? this.HitBullets<IHitBulletTypeOnlyDropAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypePlayerAttack:
			_o.HitBullets.Value = (this.HitBullets<IHitBulletTypePlayerAttack>().HasValue ? this.HitBullets<IHitBulletTypePlayerAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypePlayerOrThrenodianAttack:
			_o.HitBullets.Value = (this.HitBullets<IHitBulletTypePlayerOrThrenodianAttack>().HasValue ? this.HitBullets<IHitBulletTypePlayerOrThrenodianAttack>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IConditionHitConfigWithBullet> Pack(FlatBufferBuilder builder, IConditionHitConfigWithBulletT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionsOffset = ((_o.Conditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Conditions));
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		THitBulletType hitBullets_type = ((_o.HitBullets != null) ? _o.HitBullets.Type : THitBulletType.NONE);
		int hitBulletsOffset = ((_o.HitBullets != null) ? THitBulletTypeUnion.Pack(builder, _o.HitBullets) : 0);
		return CreateIConditionHitConfigWithBullet(builder, conditionsOffset, stateOffset, hitBullets_type, hitBulletsOffset);
	}
}
