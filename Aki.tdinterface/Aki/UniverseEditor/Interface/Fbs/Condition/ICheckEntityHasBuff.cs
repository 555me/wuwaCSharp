using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEntityHasBuff : IFlatbufferObject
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

	public bool HasBuff
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ICheckEntityHasBuff GetRootAsICheckEntityHasBuff(ByteBuffer _bb)
	{
		return GetRootAsICheckEntityHasBuff(_bb, default);
	}

	public static ICheckEntityHasBuff GetRootAsICheckEntityHasBuff(ByteBuffer _bb, ICheckEntityHasBuff obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEntityHasBuff __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckEntityHasBuff> CreateICheckEntityHasBuff(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, Offset<IMonsterBuffContainer> TargetOffset = default(Offset<IMonsterBuffContainer>), long BuffId = 0L, bool HasBuff = false)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddBuffId(builder, BuffId);
		AddTarget(builder, TargetOffset);
		AddHasBuff(builder, HasBuff);
		AddType(builder, Type);
		return EndICheckEntityHasBuff(builder);
	}

	public static void StartICheckEntityHasBuff(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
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

	public static void AddHasBuff(FlatBufferBuilder builder, bool hasBuff)
	{
		builder.AddBool(3, hasBuff, false);
	}

	public static Offset<ICheckEntityHasBuff> EndICheckEntityHasBuff(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckEntityHasBuff>(builder.EndTable());
	}

	public ICheckEntityHasBuffT UnPack()
	{
		ICheckEntityHasBuffT checkEntityHasBuffT = new ICheckEntityHasBuffT();
		UnPackTo(checkEntityHasBuffT);
		return checkEntityHasBuffT;
	}

	public void UnPackTo(ICheckEntityHasBuffT _o)
	{
		_o.Type = Type;
		_o.Target = (Target.HasValue ? Target.Value.UnPack() : null);
		_o.BuffId = BuffId;
		_o.HasBuff = HasBuff;
	}

	public static Offset<ICheckEntityHasBuff> Pack(FlatBufferBuilder builder, ICheckEntityHasBuffT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMonsterBuffContainer> targetOffset = ((_o.Target == null) ? default(Offset<IMonsterBuffContainer>) : IMonsterBuffContainer.Pack(builder, _o.Target));
		return CreateICheckEntityHasBuff(builder, _o.Type, targetOffset, _o.BuffId, _o.HasBuff);
	}
}
