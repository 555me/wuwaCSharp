using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAssistCharacterMoveToPoint : IFlatbufferObject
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

	public TAssistCharacterMoveType MoveTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TAssistCharacterMoveType.NONE;
			}
			return (TAssistCharacterMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAssistCharacterMoveToPoint GetRootAsIAssistCharacterMoveToPoint(ByteBuffer _bb)
	{
		return GetRootAsIAssistCharacterMoveToPoint(_bb, default);
	}

	public static IAssistCharacterMoveToPoint GetRootAsIAssistCharacterMoveToPoint(ByteBuffer _bb, IAssistCharacterMoveToPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAssistCharacterMoveToPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAssistCharacterNavigationMove MoveTypeAsIAssistCharacterNavigationMove()
	{
		return this.MoveType<IAssistCharacterNavigationMove>().Value;
	}

	public IAssistCharacterSplineMove MoveTypeAsIAssistCharacterSplineMove()
	{
		return this.MoveType<IAssistCharacterSplineMove>().Value;
	}

	public static Offset<IAssistCharacterMoveToPoint> CreateIAssistCharacterMoveToPoint(FlatBufferBuilder builder, EExecClientBattleActionType Type = EExecClientBattleActionType.SendTagEventToControlCharacter, int AssistCharacterId = 0, TAssistCharacterMoveType MoveType_type = TAssistCharacterMoveType.NONE, int MoveTypeOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMoveType(builder, MoveTypeOffset);
		AddAssistCharacterId(builder, AssistCharacterId);
		AddMoveTypeType(builder, MoveType_type);
		AddType(builder, Type);
		return EndIAssistCharacterMoveToPoint(builder);
	}

	public static void StartIAssistCharacterMoveToPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EExecClientBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAssistCharacterId(FlatBufferBuilder builder, int assistCharacterId)
	{
		builder.AddInt(1, assistCharacterId, 0);
	}

	public static void AddMoveTypeType(FlatBufferBuilder builder, TAssistCharacterMoveType moveTypeType)
	{
		builder.AddByte(2, (byte)moveTypeType, (byte)0);
	}

	public static void AddMoveType(FlatBufferBuilder builder, int moveTypeOffset)
	{
		builder.AddOffset(3, moveTypeOffset, 0);
	}

	public static Offset<IAssistCharacterMoveToPoint> EndIAssistCharacterMoveToPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAssistCharacterMoveToPoint>(builder.EndTable());
	}

	public IAssistCharacterMoveToPointT UnPack()
	{
		IAssistCharacterMoveToPointT assistCharacterMoveToPointT = new IAssistCharacterMoveToPointT();
		UnPackTo(assistCharacterMoveToPointT);
		return assistCharacterMoveToPointT;
	}

	public void UnPackTo(IAssistCharacterMoveToPointT _o)
	{
		_o.Type = Type;
		_o.AssistCharacterId = AssistCharacterId;
		_o.MoveType = new TAssistCharacterMoveTypeUnion();
		_o.MoveType.Type = MoveTypeType;
		switch (MoveTypeType)
		{
		case TAssistCharacterMoveType.IAssistCharacterNavigationMove:
			_o.MoveType.Value = (this.MoveType<IAssistCharacterNavigationMove>().HasValue ? this.MoveType<IAssistCharacterNavigationMove>().Value.UnPack() : null);
			break;
		case TAssistCharacterMoveType.IAssistCharacterSplineMove:
			_o.MoveType.Value = (this.MoveType<IAssistCharacterSplineMove>().HasValue ? this.MoveType<IAssistCharacterSplineMove>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IAssistCharacterMoveToPoint> Pack(FlatBufferBuilder builder, IAssistCharacterMoveToPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TAssistCharacterMoveType moveType_type = ((_o.MoveType != null) ? _o.MoveType.Type : TAssistCharacterMoveType.NONE);
		int moveTypeOffset = ((_o.MoveType != null) ? TAssistCharacterMoveTypeUnion.Pack(builder, _o.MoveType) : 0);
		return CreateIAssistCharacterMoveToPoint(builder, _o.Type, _o.AssistCharacterId, moveType_type, moveTypeOffset);
	}
}
