using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMechStuntLevelFly : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMechStuntType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMechStuntType.Dive;
			}
			return (EMechStuntType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMechStuntLevelFly GetRootAsIMechStuntLevelFly(ByteBuffer _bb)
	{
		return GetRootAsIMechStuntLevelFly(_bb, default);
	}

	public static IMechStuntLevelFly GetRootAsIMechStuntLevelFly(ByteBuffer _bb, IMechStuntLevelFly obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechStuntLevelFly __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMechStuntLevelFly> CreateIMechStuntLevelFly(FlatBufferBuilder builder, EMechStuntType Type = EMechStuntType.Dive)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMechStuntLevelFly(builder);
	}

	public static void StartIMechStuntLevelFly(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMechStuntType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMechStuntLevelFly> EndIMechStuntLevelFly(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechStuntLevelFly>(builder.EndTable());
	}

	public IMechStuntLevelFlyT UnPack()
	{
		IMechStuntLevelFlyT mechStuntLevelFlyT = new IMechStuntLevelFlyT();
		UnPackTo(mechStuntLevelFlyT);
		return mechStuntLevelFlyT;
	}

	public void UnPackTo(IMechStuntLevelFlyT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMechStuntLevelFly> Pack(FlatBufferBuilder builder, IMechStuntLevelFlyT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMechStuntLevelFly(builder, _o.Type);
	}
}
