using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPointGroupGenerateType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPointGroupGenerateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPointGroupGenerateType.Layer;
			}
			return (EPointGroupGenerateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPointGroupGenerateType GetRootAsIPointGroupGenerateType(ByteBuffer _bb)
	{
		return GetRootAsIPointGroupGenerateType(_bb, default);
	}

	public static IPointGroupGenerateType GetRootAsIPointGroupGenerateType(ByteBuffer _bb, IPointGroupGenerateType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPointGroupGenerateType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPointGroupGenerateType> CreateIPointGroupGenerateType(FlatBufferBuilder builder, EPointGroupGenerateType Type = EPointGroupGenerateType.Layer)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPointGroupGenerateType(builder);
	}

	public static void StartIPointGroupGenerateType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPointGroupGenerateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPointGroupGenerateType> EndIPointGroupGenerateType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPointGroupGenerateType>(builder.EndTable());
	}

	public IPointGroupGenerateTypeT UnPack()
	{
		IPointGroupGenerateTypeT pointGroupGenerateTypeT = new IPointGroupGenerateTypeT();
		UnPackTo(pointGroupGenerateTypeT);
		return pointGroupGenerateTypeT;
	}

	public void UnPackTo(IPointGroupGenerateTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPointGroupGenerateType> Pack(FlatBufferBuilder builder, IPointGroupGenerateTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPointGroupGenerateType(builder, _o.Type);
	}
}
