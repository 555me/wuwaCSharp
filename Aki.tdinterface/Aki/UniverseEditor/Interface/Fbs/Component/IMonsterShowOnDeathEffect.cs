using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterShowOnDeathEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMonsterShowOnDeathType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMonsterShowOnDeathType.Effect;
			}
			return (EMonsterShowOnDeathType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EffectId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMonsterShowOnDeathEffect GetRootAsIMonsterShowOnDeathEffect(ByteBuffer _bb)
	{
		return GetRootAsIMonsterShowOnDeathEffect(_bb, default);
	}

	public static IMonsterShowOnDeathEffect GetRootAsIMonsterShowOnDeathEffect(ByteBuffer _bb, IMonsterShowOnDeathEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterShowOnDeathEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterShowOnDeathEffect> CreateIMonsterShowOnDeathEffect(FlatBufferBuilder builder, EMonsterShowOnDeathType Type = EMonsterShowOnDeathType.Effect, int EffectId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEffectId(builder, EffectId);
		AddType(builder, Type);
		return EndIMonsterShowOnDeathEffect(builder);
	}

	public static void StartIMonsterShowOnDeathEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMonsterShowOnDeathType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEffectId(FlatBufferBuilder builder, int effectId)
	{
		builder.AddInt(1, effectId, 0);
	}

	public static Offset<IMonsterShowOnDeathEffect> EndIMonsterShowOnDeathEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterShowOnDeathEffect>(builder.EndTable());
	}

	public IMonsterShowOnDeathEffectT UnPack()
	{
		IMonsterShowOnDeathEffectT monsterShowOnDeathEffectT = new IMonsterShowOnDeathEffectT();
		UnPackTo(monsterShowOnDeathEffectT);
		return monsterShowOnDeathEffectT;
	}

	public void UnPackTo(IMonsterShowOnDeathEffectT _o)
	{
		_o.Type = Type;
		_o.EffectId = EffectId;
	}

	public static Offset<IMonsterShowOnDeathEffect> Pack(FlatBufferBuilder builder, IMonsterShowOnDeathEffectT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterShowOnDeathEffect(builder, _o.Type, _o.EffectId);
	}
}
