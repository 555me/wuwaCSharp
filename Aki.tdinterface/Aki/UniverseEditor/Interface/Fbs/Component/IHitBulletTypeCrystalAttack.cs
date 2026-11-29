using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitBulletTypeCrystalAttack : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHitBulletType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHitBulletType.OnlyDropAttack;
			}
			return (EHitBulletType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? TrackOffset
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHitBulletTypeCrystalAttack GetRootAsIHitBulletTypeCrystalAttack(ByteBuffer _bb)
	{
		return GetRootAsIHitBulletTypeCrystalAttack(_bb, default);
	}

	public static IHitBulletTypeCrystalAttack GetRootAsIHitBulletTypeCrystalAttack(ByteBuffer _bb, IHitBulletTypeCrystalAttack obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitBulletTypeCrystalAttack __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHitBulletTypeCrystalAttack> CreateIHitBulletTypeCrystalAttack(FlatBufferBuilder builder, EHitBulletType Type = EHitBulletType.OnlyDropAttack, Offset<IVectorInfo> TrackOffsetOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTrackOffset(builder, TrackOffsetOffset);
		AddType(builder, Type);
		return EndIHitBulletTypeCrystalAttack(builder);
	}

	public static void StartIHitBulletTypeCrystalAttack(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EHitBulletType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTrackOffset(FlatBufferBuilder builder, Offset<IVectorInfo> trackOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, trackOffsetOffset.Value, 0);
	}

	public static Offset<IHitBulletTypeCrystalAttack> EndIHitBulletTypeCrystalAttack(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitBulletTypeCrystalAttack>(builder.EndTable());
	}

	public IHitBulletTypeCrystalAttackT UnPack()
	{
		IHitBulletTypeCrystalAttackT hitBulletTypeCrystalAttackT = new IHitBulletTypeCrystalAttackT();
		UnPackTo(hitBulletTypeCrystalAttackT);
		return hitBulletTypeCrystalAttackT;
	}

	public void UnPackTo(IHitBulletTypeCrystalAttackT _o)
	{
		_o.Type = Type;
		_o.TrackOffset = (TrackOffset.HasValue ? TrackOffset.Value.UnPack() : null);
	}

	public static Offset<IHitBulletTypeCrystalAttack> Pack(FlatBufferBuilder builder, IHitBulletTypeCrystalAttackT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> trackOffsetOffset = ((_o.TrackOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.TrackOffset));
		return CreateIHitBulletTypeCrystalAttack(builder, _o.Type, trackOffsetOffset);
	}
}
