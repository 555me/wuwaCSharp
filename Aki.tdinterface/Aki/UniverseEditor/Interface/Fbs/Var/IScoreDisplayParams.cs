using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IScoreDisplayParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EScoreDisplayDataSource Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EScoreDisplayDataSource.Var;
			}
			return (EScoreDisplayDataSource)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IScoreDisplayParams GetRootAsIScoreDisplayParams(ByteBuffer _bb)
	{
		return GetRootAsIScoreDisplayParams(_bb, default);
	}

	public static IScoreDisplayParams GetRootAsIScoreDisplayParams(ByteBuffer _bb, IScoreDisplayParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IScoreDisplayParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IScoreDisplayParams> CreateIScoreDisplayParams(FlatBufferBuilder builder, EScoreDisplayDataSource Type = EScoreDisplayDataSource.Var)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIScoreDisplayParams(builder);
	}

	public static void StartIScoreDisplayParams(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EScoreDisplayDataSource type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IScoreDisplayParams> EndIScoreDisplayParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IScoreDisplayParams>(builder.EndTable());
	}

	public IScoreDisplayParamsT UnPack()
	{
		IScoreDisplayParamsT scoreDisplayParamsT = new IScoreDisplayParamsT();
		UnPackTo(scoreDisplayParamsT);
		return scoreDisplayParamsT;
	}

	public void UnPackTo(IScoreDisplayParamsT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IScoreDisplayParams> Pack(FlatBufferBuilder builder, IScoreDisplayParamsT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIScoreDisplayParams(builder, _o.Type);
	}
}
