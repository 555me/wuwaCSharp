using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAiAssistCharacterStopMoveToPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExecBattleActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExecBattleActionType.SetBattleTags;
			}
			return (EExecBattleActionType)__p.bb.Get(num + __p.bb_pos);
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

	public static IAiAssistCharacterStopMoveToPoint GetRootAsIAiAssistCharacterStopMoveToPoint(ByteBuffer _bb)
	{
		return GetRootAsIAiAssistCharacterStopMoveToPoint(_bb, default);
	}

	public static IAiAssistCharacterStopMoveToPoint GetRootAsIAiAssistCharacterStopMoveToPoint(ByteBuffer _bb, IAiAssistCharacterStopMoveToPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAiAssistCharacterStopMoveToPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAiAssistCharacterStopMoveToPoint> CreateIAiAssistCharacterStopMoveToPoint(FlatBufferBuilder builder, EExecBattleActionType Type = EExecBattleActionType.SetBattleTags, int AssistCharacterId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAssistCharacterId(builder, AssistCharacterId);
		AddType(builder, Type);
		return EndIAiAssistCharacterStopMoveToPoint(builder);
	}

	public static void StartIAiAssistCharacterStopMoveToPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExecBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAssistCharacterId(FlatBufferBuilder builder, int assistCharacterId)
	{
		builder.AddInt(1, assistCharacterId, 0);
	}

	public static Offset<IAiAssistCharacterStopMoveToPoint> EndIAiAssistCharacterStopMoveToPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAiAssistCharacterStopMoveToPoint>(builder.EndTable());
	}

	public IAiAssistCharacterStopMoveToPointT UnPack()
	{
		IAiAssistCharacterStopMoveToPointT aiAssistCharacterStopMoveToPointT = new IAiAssistCharacterStopMoveToPointT();
		UnPackTo(aiAssistCharacterStopMoveToPointT);
		return aiAssistCharacterStopMoveToPointT;
	}

	public void UnPackTo(IAiAssistCharacterStopMoveToPointT _o)
	{
		_o.Type = Type;
		_o.AssistCharacterId = AssistCharacterId;
	}

	public static Offset<IAiAssistCharacterStopMoveToPoint> Pack(FlatBufferBuilder builder, IAiAssistCharacterStopMoveToPointT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAiAssistCharacterStopMoveToPoint(builder, _o.Type, _o.AssistCharacterId);
	}
}
