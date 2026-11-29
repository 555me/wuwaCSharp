using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitBulletTypeOnlyDropAttack : IFlatbufferObject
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

	public static IHitBulletTypeOnlyDropAttack GetRootAsIHitBulletTypeOnlyDropAttack(ByteBuffer _bb)
	{
		return GetRootAsIHitBulletTypeOnlyDropAttack(_bb, default);
	}

	public static IHitBulletTypeOnlyDropAttack GetRootAsIHitBulletTypeOnlyDropAttack(ByteBuffer _bb, IHitBulletTypeOnlyDropAttack obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitBulletTypeOnlyDropAttack __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHitBulletTypeOnlyDropAttack> CreateIHitBulletTypeOnlyDropAttack(FlatBufferBuilder builder, EHitBulletType Type = EHitBulletType.OnlyDropAttack)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHitBulletTypeOnlyDropAttack(builder);
	}

	public static void StartIHitBulletTypeOnlyDropAttack(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EHitBulletType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHitBulletTypeOnlyDropAttack> EndIHitBulletTypeOnlyDropAttack(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitBulletTypeOnlyDropAttack>(builder.EndTable());
	}

	public IHitBulletTypeOnlyDropAttackT UnPack()
	{
		IHitBulletTypeOnlyDropAttackT hitBulletTypeOnlyDropAttackT = new IHitBulletTypeOnlyDropAttackT();
		UnPackTo(hitBulletTypeOnlyDropAttackT);
		return hitBulletTypeOnlyDropAttackT;
	}

	public void UnPackTo(IHitBulletTypeOnlyDropAttackT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHitBulletTypeOnlyDropAttack> Pack(FlatBufferBuilder builder, IHitBulletTypeOnlyDropAttackT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHitBulletTypeOnlyDropAttack(builder, _o.Type);
	}
}
