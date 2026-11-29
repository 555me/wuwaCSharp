using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IScoreDisplayMaterialParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EParamsPreset Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EParamsPreset.Decal;
			}
			return (EParamsPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IScoreDisplayParamsVar? ScoreDisplayParams
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IScoreDisplayParamsVar).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IScoreDisplayMaterialParams GetRootAsIScoreDisplayMaterialParams(ByteBuffer _bb)
	{
		return GetRootAsIScoreDisplayMaterialParams(_bb, default);
	}

	public static IScoreDisplayMaterialParams GetRootAsIScoreDisplayMaterialParams(ByteBuffer _bb, IScoreDisplayMaterialParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IScoreDisplayMaterialParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IScoreDisplayMaterialParams> CreateIScoreDisplayMaterialParams(FlatBufferBuilder builder, EParamsPreset Type = EParamsPreset.Decal, Offset<IScoreDisplayParamsVar> ScoreDisplayParamsOffset = default(Offset<IScoreDisplayParamsVar>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddScoreDisplayParams(builder, ScoreDisplayParamsOffset);
		AddType(builder, Type);
		return EndIScoreDisplayMaterialParams(builder);
	}

	public static void StartIScoreDisplayMaterialParams(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EParamsPreset type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddScoreDisplayParams(FlatBufferBuilder builder, Offset<IScoreDisplayParamsVar> scoreDisplayParamsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, scoreDisplayParamsOffset.Value, 0);
	}

	public static Offset<IScoreDisplayMaterialParams> EndIScoreDisplayMaterialParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IScoreDisplayMaterialParams>(builder.EndTable());
	}

	public IScoreDisplayMaterialParamsT UnPack()
	{
		IScoreDisplayMaterialParamsT scoreDisplayMaterialParamsT = new IScoreDisplayMaterialParamsT();
		UnPackTo(scoreDisplayMaterialParamsT);
		return scoreDisplayMaterialParamsT;
	}

	public void UnPackTo(IScoreDisplayMaterialParamsT _o)
	{
		_o.Type = Type;
		_o.ScoreDisplayParams = (ScoreDisplayParams.HasValue ? ScoreDisplayParams.Value.UnPack() : null);
	}

	public static Offset<IScoreDisplayMaterialParams> Pack(FlatBufferBuilder builder, IScoreDisplayMaterialParamsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IScoreDisplayParamsVar> scoreDisplayParamsOffset = ((_o.ScoreDisplayParams == null) ? default(Offset<IScoreDisplayParamsVar>) : IScoreDisplayParamsVar.Pack(builder, _o.ScoreDisplayParams));
		return CreateIScoreDisplayMaterialParams(builder, _o.Type, scoreDisplayParamsOffset);
	}
}
