using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPathLineFacingType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPathLineFacingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPathLineFacingType.Current;
			}
			return (EPathLineFacingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPathLineFacingType GetRootAsIPathLineFacingType(ByteBuffer _bb)
	{
		return GetRootAsIPathLineFacingType(_bb, default);
	}

	public static IPathLineFacingType GetRootAsIPathLineFacingType(ByteBuffer _bb, IPathLineFacingType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPathLineFacingType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPathLineFacingType> CreateIPathLineFacingType(FlatBufferBuilder builder, EPathLineFacingType Type = EPathLineFacingType.Current)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPathLineFacingType(builder);
	}

	public static void StartIPathLineFacingType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPathLineFacingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPathLineFacingType> EndIPathLineFacingType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPathLineFacingType>(builder.EndTable());
	}

	public IPathLineFacingTypeT UnPack()
	{
		IPathLineFacingTypeT pathLineFacingTypeT = new IPathLineFacingTypeT();
		UnPackTo(pathLineFacingTypeT);
		return pathLineFacingTypeT;
	}

	public void UnPackTo(IPathLineFacingTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPathLineFacingType> Pack(FlatBufferBuilder builder, IPathLineFacingTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPathLineFacingType(builder, _o.Type);
	}
}
