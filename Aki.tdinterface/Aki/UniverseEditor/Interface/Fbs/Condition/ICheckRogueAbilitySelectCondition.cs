using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckRogueAbilitySelectCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BoardId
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

	public bool IsReceived
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckRogueAbilitySelectCondition GetRootAsICheckRogueAbilitySelectCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckRogueAbilitySelectCondition(_bb, default);
	}

	public static ICheckRogueAbilitySelectCondition GetRootAsICheckRogueAbilitySelectCondition(ByteBuffer _bb, ICheckRogueAbilitySelectCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckRogueAbilitySelectCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckRogueAbilitySelectCondition> CreateICheckRogueAbilitySelectCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int BoardId = 0, bool IsReceived = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBoardId(builder, BoardId);
		AddIsReceived(builder, IsReceived);
		AddType(builder, Type);
		return EndICheckRogueAbilitySelectCondition(builder);
	}

	public static void StartICheckRogueAbilitySelectCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBoardId(FlatBufferBuilder builder, int boardId)
	{
		builder.AddInt(1, boardId, 0);
	}

	public static void AddIsReceived(FlatBufferBuilder builder, bool isReceived)
	{
		builder.AddBool(2, isReceived, false);
	}

	public static Offset<ICheckRogueAbilitySelectCondition> EndICheckRogueAbilitySelectCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckRogueAbilitySelectCondition>(builder.EndTable());
	}

	public ICheckRogueAbilitySelectConditionT UnPack()
	{
		ICheckRogueAbilitySelectConditionT checkRogueAbilitySelectConditionT = new ICheckRogueAbilitySelectConditionT();
		UnPackTo(checkRogueAbilitySelectConditionT);
		return checkRogueAbilitySelectConditionT;
	}

	public void UnPackTo(ICheckRogueAbilitySelectConditionT _o)
	{
		_o.Type = Type;
		_o.BoardId = BoardId;
		_o.IsReceived = IsReceived;
	}

	public static Offset<ICheckRogueAbilitySelectCondition> Pack(FlatBufferBuilder builder, ICheckRogueAbilitySelectConditionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckRogueAbilitySelectCondition(builder, _o.Type, _o.BoardId, _o.IsReceived);
	}
}
