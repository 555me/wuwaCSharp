using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitBulletTypePlayerOrThrenodianAttack : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHitBulletTypePlayerOrThrenodianAttack GetRootAsIHitBulletTypePlayerOrThrenodianAttack(ByteBuffer _bb)
	{
		return GetRootAsIHitBulletTypePlayerOrThrenodianAttack(_bb, default);
	}

	public static IHitBulletTypePlayerOrThrenodianAttack GetRootAsIHitBulletTypePlayerOrThrenodianAttack(ByteBuffer _bb, IHitBulletTypePlayerOrThrenodianAttack obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitBulletTypePlayerOrThrenodianAttack __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHitBulletTypePlayerOrThrenodianAttack> CreateIHitBulletTypePlayerOrThrenodianAttack(FlatBufferBuilder builder, EHitBulletType Type = EHitBulletType.OnlyDropAttack)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHitBulletTypePlayerOrThrenodianAttack(builder);
	}

	public static void StartIHitBulletTypePlayerOrThrenodianAttack(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EHitBulletType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHitBulletTypePlayerOrThrenodianAttack> EndIHitBulletTypePlayerOrThrenodianAttack(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitBulletTypePlayerOrThrenodianAttack>(builder.EndTable());
	}

	public IHitBulletTypePlayerOrThrenodianAttackT UnPack()
	{
		IHitBulletTypePlayerOrThrenodianAttackT hitBulletTypePlayerOrThrenodianAttackT = new IHitBulletTypePlayerOrThrenodianAttackT();
		UnPackTo(hitBulletTypePlayerOrThrenodianAttackT);
		return hitBulletTypePlayerOrThrenodianAttackT;
	}

	public void UnPackTo(IHitBulletTypePlayerOrThrenodianAttackT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHitBulletTypePlayerOrThrenodianAttack> Pack(FlatBufferBuilder builder, IHitBulletTypePlayerOrThrenodianAttackT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHitBulletTypePlayerOrThrenodianAttack(builder, _o.Type);
	}
}
