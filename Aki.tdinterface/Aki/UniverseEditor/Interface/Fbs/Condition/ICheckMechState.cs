using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckMechState : IFlatbufferObject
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

	public ICheckPlayerInMech? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICheckPlayerInMech).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckMechState GetRootAsICheckMechState(ByteBuffer _bb)
	{
		return GetRootAsICheckMechState(_bb, default);
	}

	public static ICheckMechState GetRootAsICheckMechState(ByteBuffer _bb, ICheckMechState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckMechState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckMechState> CreateICheckMechState(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, Offset<ICheckPlayerInMech> ConditionOffset = default(Offset<ICheckPlayerInMech>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCondition(builder, ConditionOffset);
		AddType(builder, Type);
		return EndICheckMechState(builder);
	}

	public static void StartICheckMechState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<ICheckPlayerInMech> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionOffset.Value, 0);
	}

	public static Offset<ICheckMechState> EndICheckMechState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckMechState>(builder.EndTable());
	}

	public ICheckMechStateT UnPack()
	{
		ICheckMechStateT checkMechStateT = new ICheckMechStateT();
		UnPackTo(checkMechStateT);
		return checkMechStateT;
	}

	public void UnPackTo(ICheckMechStateT _o)
	{
		_o.Type = Type;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
	}

	public static Offset<ICheckMechState> Pack(FlatBufferBuilder builder, ICheckMechStateT _o)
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
		Offset<ICheckPlayerInMech> conditionOffset = ((_o.Condition == null) ? default(Offset<ICheckPlayerInMech>) : ICheckPlayerInMech.Pack(builder, _o.Condition));
		return CreateICheckMechState(builder, _o.Type, conditionOffset);
	}
}
