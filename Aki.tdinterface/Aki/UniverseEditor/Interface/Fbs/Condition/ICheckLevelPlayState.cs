using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckLevelPlayState : IFlatbufferObject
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

	public int LevelId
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ELevelPlayState State
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ELevelPlayState.Close;
			}
			return (ELevelPlayState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckLevelPlayState GetRootAsICheckLevelPlayState(ByteBuffer _bb)
	{
		return GetRootAsICheckLevelPlayState(_bb, default);
	}

	public static ICheckLevelPlayState GetRootAsICheckLevelPlayState(ByteBuffer _bb, ICheckLevelPlayState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckLevelPlayState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckLevelPlayState> CreateICheckLevelPlayState(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int LevelId = 0, ECompare Compare = ECompare.Eq, ELevelPlayState State = ELevelPlayState.Close)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddLevelId(builder, LevelId);
		AddState(builder, State);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckLevelPlayState(builder);
	}

	public static void StartICheckLevelPlayState(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(1, levelId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static void AddState(FlatBufferBuilder builder, ELevelPlayState state)
	{
		builder.AddByte(3, (byte)state, (byte)0);
	}

	public static Offset<ICheckLevelPlayState> EndICheckLevelPlayState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckLevelPlayState>(builder.EndTable());
	}

	public ICheckLevelPlayStateT UnPack()
	{
		ICheckLevelPlayStateT checkLevelPlayStateT = new ICheckLevelPlayStateT();
		UnPackTo(checkLevelPlayStateT);
		return checkLevelPlayStateT;
	}

	public void UnPackTo(ICheckLevelPlayStateT _o)
	{
		_o.Type = Type;
		_o.LevelId = LevelId;
		_o.Compare = Compare;
		_o.State = State;
	}

	public static Offset<ICheckLevelPlayState> Pack(FlatBufferBuilder builder, ICheckLevelPlayStateT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckLevelPlayState(builder, _o.Type, _o.LevelId, _o.Compare, _o.State);
	}
}
