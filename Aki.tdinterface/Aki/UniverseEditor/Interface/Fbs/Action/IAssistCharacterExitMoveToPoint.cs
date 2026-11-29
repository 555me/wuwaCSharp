using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAssistCharacterExitMoveToPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAssistCharacterMoveToPointOption Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAssistCharacterMoveToPointOption.EnterMove;
			}
			return (EAssistCharacterMoveToPointOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AssistCharacterId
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

	public static IAssistCharacterExitMoveToPoint GetRootAsIAssistCharacterExitMoveToPoint(ByteBuffer _bb)
	{
		return GetRootAsIAssistCharacterExitMoveToPoint(_bb, default);
	}

	public static IAssistCharacterExitMoveToPoint GetRootAsIAssistCharacterExitMoveToPoint(ByteBuffer _bb, IAssistCharacterExitMoveToPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAssistCharacterExitMoveToPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAssistCharacterExitMoveToPoint> CreateIAssistCharacterExitMoveToPoint(FlatBufferBuilder builder, EAssistCharacterMoveToPointOption Type = EAssistCharacterMoveToPointOption.EnterMove, int AssistCharacterId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAssistCharacterId(builder, AssistCharacterId);
		AddType(builder, Type);
		return EndIAssistCharacterExitMoveToPoint(builder);
	}

	public static void StartIAssistCharacterExitMoveToPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAssistCharacterMoveToPointOption type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAssistCharacterId(FlatBufferBuilder builder, int assistCharacterId)
	{
		builder.AddInt(1, assistCharacterId, 0);
	}

	public static Offset<IAssistCharacterExitMoveToPoint> EndIAssistCharacterExitMoveToPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAssistCharacterExitMoveToPoint>(builder.EndTable());
	}

	public IAssistCharacterExitMoveToPointT UnPack()
	{
		IAssistCharacterExitMoveToPointT assistCharacterExitMoveToPointT = new IAssistCharacterExitMoveToPointT();
		UnPackTo(assistCharacterExitMoveToPointT);
		return assistCharacterExitMoveToPointT;
	}

	public void UnPackTo(IAssistCharacterExitMoveToPointT _o)
	{
		_o.Type = Type;
		_o.AssistCharacterId = AssistCharacterId;
	}

	public static Offset<IAssistCharacterExitMoveToPoint> Pack(FlatBufferBuilder builder, IAssistCharacterExitMoveToPointT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAssistCharacterExitMoveToPoint(builder, _o.Type, _o.AssistCharacterId);
	}
}
