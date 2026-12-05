using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAssistCharacterSplineMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAssistCharacterMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAssistCharacterMoveType.Navigation;
			}
			return (EAssistCharacterMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineId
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

	public static IAssistCharacterSplineMove GetRootAsIAssistCharacterSplineMove(ByteBuffer _bb)
	{
		return GetRootAsIAssistCharacterSplineMove(_bb, default);
	}

	public static IAssistCharacterSplineMove GetRootAsIAssistCharacterSplineMove(ByteBuffer _bb, IAssistCharacterSplineMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAssistCharacterSplineMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAssistCharacterSplineMove> CreateIAssistCharacterSplineMove(FlatBufferBuilder builder, EAssistCharacterMoveType Type = EAssistCharacterMoveType.Navigation, int SplineId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSplineId(builder, SplineId);
		AddType(builder, Type);
		return EndIAssistCharacterSplineMove(builder);
	}

	public static void StartIAssistCharacterSplineMove(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAssistCharacterMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSplineId(FlatBufferBuilder builder, int splineId)
	{
		builder.AddInt(1, splineId, 0);
	}

	public static Offset<IAssistCharacterSplineMove> EndIAssistCharacterSplineMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAssistCharacterSplineMove>(builder.EndTable());
	}

	public IAssistCharacterSplineMoveT UnPack()
	{
		IAssistCharacterSplineMoveT assistCharacterSplineMoveT = new IAssistCharacterSplineMoveT();
		UnPackTo(assistCharacterSplineMoveT);
		return assistCharacterSplineMoveT;
	}

	public void UnPackTo(IAssistCharacterSplineMoveT _o)
	{
		_o.Type = Type;
		_o.SplineId = SplineId;
	}

	public static Offset<IAssistCharacterSplineMove> Pack(FlatBufferBuilder builder, IAssistCharacterSplineMoveT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAssistCharacterSplineMove(builder, _o.Type, _o.SplineId);
	}
}
