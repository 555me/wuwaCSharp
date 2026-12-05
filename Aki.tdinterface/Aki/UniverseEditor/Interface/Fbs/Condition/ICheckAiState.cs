using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckAiState : IFlatbufferObject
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAiStateType StateType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EAiStateType.AnimalStandUp;
			}
			return (EAiStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckAiState GetRootAsICheckAiState(ByteBuffer _bb)
	{
		return GetRootAsICheckAiState(_bb, default);
	}

	public static ICheckAiState GetRootAsICheckAiState(ByteBuffer _bb, ICheckAiState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckAiState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckAiState> CreateICheckAiState(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ECompare Compare = ECompare.Eq, EAiStateType StateType = EAiStateType.AnimalStandUp)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStateType(builder, StateType);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckAiState(builder);
	}

	public static void StartICheckAiState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddStateType(FlatBufferBuilder builder, EAiStateType stateType)
	{
		builder.AddByte(2, (byte)stateType, (byte)0);
	}

	public static Offset<ICheckAiState> EndICheckAiState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckAiState>(builder.EndTable());
	}

	public ICheckAiStateT UnPack()
	{
		ICheckAiStateT checkAiStateT = new ICheckAiStateT();
		UnPackTo(checkAiStateT);
		return checkAiStateT;
	}

	public void UnPackTo(ICheckAiStateT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.StateType = StateType;
	}

	public static Offset<ICheckAiState> Pack(FlatBufferBuilder builder, ICheckAiStateT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckAiState(builder, _o.Type, _o.Compare, _o.StateType);
	}
}
