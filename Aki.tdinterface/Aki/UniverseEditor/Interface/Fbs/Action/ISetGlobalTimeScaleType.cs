using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetGlobalTimeScaleType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetTimeScaleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetTimeScaleType.Open;
			}
			return (ESetTimeScaleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetGlobalTimeScaleType GetRootAsISetGlobalTimeScaleType(ByteBuffer _bb)
	{
		return GetRootAsISetGlobalTimeScaleType(_bb, default);
	}

	public static ISetGlobalTimeScaleType GetRootAsISetGlobalTimeScaleType(ByteBuffer _bb, ISetGlobalTimeScaleType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetGlobalTimeScaleType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetGlobalTimeScaleType> CreateISetGlobalTimeScaleType(FlatBufferBuilder builder, ESetTimeScaleType Type = ESetTimeScaleType.Open)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISetGlobalTimeScaleType(builder);
	}

	public static void StartISetGlobalTimeScaleType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESetTimeScaleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISetGlobalTimeScaleType> EndISetGlobalTimeScaleType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetGlobalTimeScaleType>(builder.EndTable());
	}

	public ISetGlobalTimeScaleTypeT UnPack()
	{
		ISetGlobalTimeScaleTypeT setGlobalTimeScaleTypeT = new ISetGlobalTimeScaleTypeT();
		UnPackTo(setGlobalTimeScaleTypeT);
		return setGlobalTimeScaleTypeT;
	}

	public void UnPackTo(ISetGlobalTimeScaleTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISetGlobalTimeScaleType> Pack(FlatBufferBuilder builder, ISetGlobalTimeScaleTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetGlobalTimeScaleType(builder, _o.Type);
	}
}
