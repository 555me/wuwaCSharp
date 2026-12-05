using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAssistCharacterStopMoveToPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExecClientBattleActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExecClientBattleActionType.SendTagEventToControlCharacter;
			}
			return (EExecClientBattleActionType)__p.bb.Get(num + __p.bb_pos);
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

	public static IAssistCharacterStopMoveToPoint GetRootAsIAssistCharacterStopMoveToPoint(ByteBuffer _bb)
	{
		return GetRootAsIAssistCharacterStopMoveToPoint(_bb, default);
	}

	public static IAssistCharacterStopMoveToPoint GetRootAsIAssistCharacterStopMoveToPoint(ByteBuffer _bb, IAssistCharacterStopMoveToPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAssistCharacterStopMoveToPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAssistCharacterStopMoveToPoint> CreateIAssistCharacterStopMoveToPoint(FlatBufferBuilder builder, EExecClientBattleActionType Type = EExecClientBattleActionType.SendTagEventToControlCharacter, int AssistCharacterId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAssistCharacterId(builder, AssistCharacterId);
		AddType(builder, Type);
		return EndIAssistCharacterStopMoveToPoint(builder);
	}

	public static void StartIAssistCharacterStopMoveToPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExecClientBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAssistCharacterId(FlatBufferBuilder builder, int assistCharacterId)
	{
		builder.AddInt(1, assistCharacterId, 0);
	}

	public static Offset<IAssistCharacterStopMoveToPoint> EndIAssistCharacterStopMoveToPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAssistCharacterStopMoveToPoint>(builder.EndTable());
	}

	public IAssistCharacterStopMoveToPointT UnPack()
	{
		IAssistCharacterStopMoveToPointT assistCharacterStopMoveToPointT = new IAssistCharacterStopMoveToPointT();
		UnPackTo(assistCharacterStopMoveToPointT);
		return assistCharacterStopMoveToPointT;
	}

	public void UnPackTo(IAssistCharacterStopMoveToPointT _o)
	{
		_o.Type = Type;
		_o.AssistCharacterId = AssistCharacterId;
	}

	public static Offset<IAssistCharacterStopMoveToPoint> Pack(FlatBufferBuilder builder, IAssistCharacterStopMoveToPointT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAssistCharacterStopMoveToPoint(builder, _o.Type, _o.AssistCharacterId);
	}
}
