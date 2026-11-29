using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMidViewDistance : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EViewDistanceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EViewDistanceType.Low;
			}
			return (EViewDistanceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMidViewDistance GetRootAsIMidViewDistance(ByteBuffer _bb)
	{
		return GetRootAsIMidViewDistance(_bb, default);
	}

	public static IMidViewDistance GetRootAsIMidViewDistance(ByteBuffer _bb, IMidViewDistance obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMidViewDistance __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMidViewDistance> CreateIMidViewDistance(FlatBufferBuilder builder, EViewDistanceType Type = EViewDistanceType.Low)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMidViewDistance(builder);
	}

	public static void StartIMidViewDistance(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EViewDistanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMidViewDistance> EndIMidViewDistance(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMidViewDistance>(builder.EndTable());
	}

	public IMidViewDistanceT UnPack()
	{
		IMidViewDistanceT midViewDistanceT = new IMidViewDistanceT();
		UnPackTo(midViewDistanceT);
		return midViewDistanceT;
	}

	public void UnPackTo(IMidViewDistanceT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMidViewDistance> Pack(FlatBufferBuilder builder, IMidViewDistanceT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMidViewDistance(builder, _o.Type);
	}
}
