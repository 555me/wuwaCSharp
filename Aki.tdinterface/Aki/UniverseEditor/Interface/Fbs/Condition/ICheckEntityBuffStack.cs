using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEntityBuffStack : IFlatbufferObject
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

	public IMonsterBuffContainer? Target
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMonsterBuffContainer).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public long BuffId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Stack
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ICheckEntityBuffStack GetRootAsICheckEntityBuffStack(ByteBuffer _bb)
	{
		return GetRootAsICheckEntityBuffStack(_bb, default);
	}

	public static ICheckEntityBuffStack GetRootAsICheckEntityBuffStack(ByteBuffer _bb, ICheckEntityBuffStack obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEntityBuffStack __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckEntityBuffStack> CreateICheckEntityBuffStack(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, Offset<IMonsterBuffContainer> TargetOffset = default(Offset<IMonsterBuffContainer>), long BuffId = 0L, ECompare Compare = ECompare.Eq, int Stack = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBuffId(builder, BuffId);
		AddStack(builder, Stack);
		AddTarget(builder, TargetOffset);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckEntityBuffStack(builder);
	}

	public static void StartICheckEntityBuffStack(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, Offset<IMonsterBuffContainer> targetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, targetOffset.Value, 0);
	}

	public static void AddBuffId(FlatBufferBuilder builder, long buffId)
	{
		builder.AddLong(2, buffId, 0L);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(3, (byte)compare, (byte)0);
	}

	public static void AddStack(FlatBufferBuilder builder, int stack)
	{
		builder.AddInt(4, stack, 0);
	}

	public static Offset<ICheckEntityBuffStack> EndICheckEntityBuffStack(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckEntityBuffStack>(builder.EndTable());
	}

	public ICheckEntityBuffStackT UnPack()
	{
		ICheckEntityBuffStackT checkEntityBuffStackT = new ICheckEntityBuffStackT();
		UnPackTo(checkEntityBuffStackT);
		return checkEntityBuffStackT;
	}

	public void UnPackTo(ICheckEntityBuffStackT _o)
	{
		_o.Type = Type;
		_o.Target = (Target.HasValue ? Target.Value.UnPack() : null);
		_o.BuffId = BuffId;
		_o.Compare = Compare;
		_o.Stack = Stack;
	}

	public static Offset<ICheckEntityBuffStack> Pack(FlatBufferBuilder builder, ICheckEntityBuffStackT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMonsterBuffContainer> targetOffset = ((_o.Target == null) ? default(Offset<IMonsterBuffContainer>) : IMonsterBuffContainer.Pack(builder, _o.Target));
		return CreateICheckEntityBuffStack(builder, _o.Type, targetOffset, _o.BuffId, _o.Compare, _o.Stack);
	}
}
