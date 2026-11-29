using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IHitPlayerLastZoneResult : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartSkillResultType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartSkillResultType.NoBust;
			}
			return (EDartSkillResultType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int HitTimes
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

	public static IHitPlayerLastZoneResult GetRootAsIHitPlayerLastZoneResult(ByteBuffer _bb)
	{
		return GetRootAsIHitPlayerLastZoneResult(_bb, default);
	}

	public static IHitPlayerLastZoneResult GetRootAsIHitPlayerLastZoneResult(ByteBuffer _bb, IHitPlayerLastZoneResult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitPlayerLastZoneResult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHitPlayerLastZoneResult> CreateIHitPlayerLastZoneResult(FlatBufferBuilder builder, EDartSkillResultType Type = EDartSkillResultType.NoBust, int HitTimes = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddHitTimes(builder, HitTimes);
		AddType(builder, Type);
		return EndIHitPlayerLastZoneResult(builder);
	}

	public static void StartIHitPlayerLastZoneResult(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDartSkillResultType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHitTimes(FlatBufferBuilder builder, int hitTimes)
	{
		builder.AddInt(1, hitTimes, 0);
	}

	public static Offset<IHitPlayerLastZoneResult> EndIHitPlayerLastZoneResult(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitPlayerLastZoneResult>(builder.EndTable());
	}

	public IHitPlayerLastZoneResultT UnPack()
	{
		IHitPlayerLastZoneResultT hitPlayerLastZoneResultT = new IHitPlayerLastZoneResultT();
		UnPackTo(hitPlayerLastZoneResultT);
		return hitPlayerLastZoneResultT;
	}

	public void UnPackTo(IHitPlayerLastZoneResultT _o)
	{
		_o.Type = Type;
		_o.HitTimes = HitTimes;
	}

	public static Offset<IHitPlayerLastZoneResult> Pack(FlatBufferBuilder builder, IHitPlayerLastZoneResultT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHitPlayerLastZoneResult(builder, _o.Type, _o.HitTimes);
	}
}
