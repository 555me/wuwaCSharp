using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITimeScaleType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETimeScaleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETimeScaleType.Global;
			}
			return (ETimeScaleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeScaleType GetRootAsITimeScaleType(ByteBuffer _bb)
	{
		return GetRootAsITimeScaleType(_bb, default);
	}

	public static ITimeScaleType GetRootAsITimeScaleType(ByteBuffer _bb, ITimeScaleType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeScaleType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeScaleType> CreateITimeScaleType(FlatBufferBuilder builder, ETimeScaleType Type = ETimeScaleType.Global)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITimeScaleType(builder);
	}

	public static void StartITimeScaleType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETimeScaleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITimeScaleType> EndITimeScaleType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeScaleType>(builder.EndTable());
	}

	public ITimeScaleTypeT UnPack()
	{
		ITimeScaleTypeT timeScaleTypeT = new ITimeScaleTypeT();
		UnPackTo(timeScaleTypeT);
		return timeScaleTypeT;
	}

	public void UnPackTo(ITimeScaleTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITimeScaleType> Pack(FlatBufferBuilder builder, ITimeScaleTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITimeScaleType(builder, _o.Type);
	}
}
