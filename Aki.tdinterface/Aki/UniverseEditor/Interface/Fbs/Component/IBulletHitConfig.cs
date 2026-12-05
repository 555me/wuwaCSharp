using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBulletHitConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public THitBulletType HitBulletType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return THitBulletType.NONE;
			}
			return (THitBulletType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IHitTimeScaleRatio? AttackerHitTimeScaleRatio
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IHitTimeScaleRatio).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IHitTimeScaleRatio? VictimHitTimeScaleRatio
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IHitTimeScaleRatio).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBulletHitConfig GetRootAsIBulletHitConfig(ByteBuffer _bb)
	{
		return GetRootAsIBulletHitConfig(_bb, default);
	}

	public static IBulletHitConfig GetRootAsIBulletHitConfig(ByteBuffer _bb, IBulletHitConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBulletHitConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? HitBullet<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHitBulletTypeAllCharacterAttack HitBulletAsIHitBulletTypeAllCharacterAttack()
	{
		return this.HitBullet<IHitBulletTypeAllCharacterAttack>().Value;
	}

	public IHitBulletTypeCrystalAttack HitBulletAsIHitBulletTypeCrystalAttack()
	{
		return this.HitBullet<IHitBulletTypeCrystalAttack>().Value;
	}

	public IHitBulletTypeFixedBulletId HitBulletAsIHitBulletTypeFixedBulletId()
	{
		return this.HitBullet<IHitBulletTypeFixedBulletId>().Value;
	}

	public IHitBulletTypeOnlyDropAttack HitBulletAsIHitBulletTypeOnlyDropAttack()
	{
		return this.HitBullet<IHitBulletTypeOnlyDropAttack>().Value;
	}

	public IHitBulletTypePlayerAttack HitBulletAsIHitBulletTypePlayerAttack()
	{
		return this.HitBullet<IHitBulletTypePlayerAttack>().Value;
	}

	public IHitBulletTypePlayerOrThrenodianAttack HitBulletAsIHitBulletTypePlayerOrThrenodianAttack()
	{
		return this.HitBullet<IHitBulletTypePlayerOrThrenodianAttack>().Value;
	}

	public static Offset<IBulletHitConfig> CreateIBulletHitConfig(FlatBufferBuilder builder, THitBulletType HitBullet_type = THitBulletType.NONE, int HitBulletOffset = 0, Offset<IHitTimeScaleRatio> AttackerHitTimeScaleRatioOffset = default(Offset<IHitTimeScaleRatio>), Offset<IHitTimeScaleRatio> VictimHitTimeScaleRatioOffset = default(Offset<IHitTimeScaleRatio>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddVictimHitTimeScaleRatio(builder, VictimHitTimeScaleRatioOffset);
		AddAttackerHitTimeScaleRatio(builder, AttackerHitTimeScaleRatioOffset);
		AddHitBullet(builder, HitBulletOffset);
		AddHitBulletType(builder, HitBullet_type);
		return EndIBulletHitConfig(builder);
	}

	public static void StartIBulletHitConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddHitBulletType(FlatBufferBuilder builder, THitBulletType hitBulletType)
	{
		builder.AddByte(0, (byte)hitBulletType, (byte)0);
	}

	public static void AddHitBullet(FlatBufferBuilder builder, int hitBulletOffset)
	{
		builder.AddOffset(1, hitBulletOffset, 0);
	}

	public static void AddAttackerHitTimeScaleRatio(FlatBufferBuilder builder, Offset<IHitTimeScaleRatio> attackerHitTimeScaleRatioOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, attackerHitTimeScaleRatioOffset.Value, 0);
	}

	public static void AddVictimHitTimeScaleRatio(FlatBufferBuilder builder, Offset<IHitTimeScaleRatio> victimHitTimeScaleRatioOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, victimHitTimeScaleRatioOffset.Value, 0);
	}

	public static Offset<IBulletHitConfig> EndIBulletHitConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBulletHitConfig>(builder.EndTable());
	}

	public IBulletHitConfigT UnPack()
	{
		IBulletHitConfigT bulletHitConfigT = new IBulletHitConfigT();
		UnPackTo(bulletHitConfigT);
		return bulletHitConfigT;
	}

	public void UnPackTo(IBulletHitConfigT _o)
	{
		_o.HitBullet = new THitBulletTypeUnion();
		_o.HitBullet.Type = HitBulletType;
		switch (HitBulletType)
		{
		case THitBulletType.IHitBulletTypeAllCharacterAttack:
			_o.HitBullet.Value = (this.HitBullet<IHitBulletTypeAllCharacterAttack>().HasValue ? this.HitBullet<IHitBulletTypeAllCharacterAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypeCrystalAttack:
			_o.HitBullet.Value = (this.HitBullet<IHitBulletTypeCrystalAttack>().HasValue ? this.HitBullet<IHitBulletTypeCrystalAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypeFixedBulletId:
			_o.HitBullet.Value = (this.HitBullet<IHitBulletTypeFixedBulletId>().HasValue ? this.HitBullet<IHitBulletTypeFixedBulletId>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypeOnlyDropAttack:
			_o.HitBullet.Value = (this.HitBullet<IHitBulletTypeOnlyDropAttack>().HasValue ? this.HitBullet<IHitBulletTypeOnlyDropAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypePlayerAttack:
			_o.HitBullet.Value = (this.HitBullet<IHitBulletTypePlayerAttack>().HasValue ? this.HitBullet<IHitBulletTypePlayerAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypePlayerOrThrenodianAttack:
			_o.HitBullet.Value = (this.HitBullet<IHitBulletTypePlayerOrThrenodianAttack>().HasValue ? this.HitBullet<IHitBulletTypePlayerOrThrenodianAttack>().Value.UnPack() : null);
			break;
		}
		_o.AttackerHitTimeScaleRatio = (AttackerHitTimeScaleRatio.HasValue ? AttackerHitTimeScaleRatio.Value.UnPack() : null);
		_o.VictimHitTimeScaleRatio = (VictimHitTimeScaleRatio.HasValue ? VictimHitTimeScaleRatio.Value.UnPack() : null);
	}

	public static Offset<IBulletHitConfig> Pack(FlatBufferBuilder builder, IBulletHitConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		THitBulletType hitBullet_type = ((_o.HitBullet != null) ? _o.HitBullet.Type : THitBulletType.NONE);
		int hitBulletOffset = ((_o.HitBullet != null) ? THitBulletTypeUnion.Pack(builder, _o.HitBullet) : 0);
		Offset<IHitTimeScaleRatio> attackerHitTimeScaleRatioOffset = ((_o.AttackerHitTimeScaleRatio == null) ? default(Offset<IHitTimeScaleRatio>) : IHitTimeScaleRatio.Pack(builder, _o.AttackerHitTimeScaleRatio));
		Offset<IHitTimeScaleRatio> victimHitTimeScaleRatioOffset = ((_o.VictimHitTimeScaleRatio == null) ? default(Offset<IHitTimeScaleRatio>) : IHitTimeScaleRatio.Pack(builder, _o.VictimHitTimeScaleRatio));
		return CreateIBulletHitConfig(builder, hitBullet_type, hitBulletOffset, attackerHitTimeScaleRatioOffset, victimHitTimeScaleRatioOffset);
	}
}
