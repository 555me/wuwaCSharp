using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISummonEntityType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESummonEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESummonEntityType.Vehicle;
			}
			return (ESummonEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISummonEntityType GetRootAsISummonEntityType(ByteBuffer _bb)
	{
		return GetRootAsISummonEntityType(_bb, default);
	}

	public static ISummonEntityType GetRootAsISummonEntityType(ByteBuffer _bb, ISummonEntityType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISummonEntityType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISummonEntityType> CreateISummonEntityType(FlatBufferBuilder builder, ESummonEntityType Type = ESummonEntityType.Vehicle)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISummonEntityType(builder);
	}

	public static void StartISummonEntityType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESummonEntityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISummonEntityType> EndISummonEntityType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISummonEntityType>(builder.EndTable());
	}

	public ISummonEntityTypeT UnPack()
	{
		ISummonEntityTypeT summonEntityTypeT = new ISummonEntityTypeT();
		UnPackTo(summonEntityTypeT);
		return summonEntityTypeT;
	}

	public void UnPackTo(ISummonEntityTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISummonEntityType> Pack(FlatBufferBuilder builder, ISummonEntityTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISummonEntityType(builder, _o.Type);
	}
}
