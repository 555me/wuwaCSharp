using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStateRepPerfSkillId : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EStateRepPerfType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EStateRepPerfType.SkillId;
			}
			return (EStateRepPerfType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public long SkillId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStateRepPerfSkillId GetRootAsIStateRepPerfSkillId(ByteBuffer _bb)
	{
		return GetRootAsIStateRepPerfSkillId(_bb, default);
	}

	public static IStateRepPerfSkillId GetRootAsIStateRepPerfSkillId(ByteBuffer _bb, IStateRepPerfSkillId obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStateRepPerfSkillId __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStateRepPerfSkillId> CreateIStateRepPerfSkillId(FlatBufferBuilder builder, EStateRepPerfType Type = EStateRepPerfType.SkillId, long SkillId = 0L)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSkillId(builder, SkillId);
		AddType(builder, Type);
		return EndIStateRepPerfSkillId(builder);
	}

	public static void StartIStateRepPerfSkillId(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EStateRepPerfType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSkillId(FlatBufferBuilder builder, long skillId)
	{
		builder.AddLong(1, skillId, 0L);
	}

	public static Offset<IStateRepPerfSkillId> EndIStateRepPerfSkillId(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStateRepPerfSkillId>(builder.EndTable());
	}

	public IStateRepPerfSkillIdT UnPack()
	{
		IStateRepPerfSkillIdT stateRepPerfSkillIdT = new IStateRepPerfSkillIdT();
		UnPackTo(stateRepPerfSkillIdT);
		return stateRepPerfSkillIdT;
	}

	public void UnPackTo(IStateRepPerfSkillIdT _o)
	{
		_o.Type = Type;
		_o.SkillId = SkillId;
	}

	public static Offset<IStateRepPerfSkillId> Pack(FlatBufferBuilder builder, IStateRepPerfSkillIdT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIStateRepPerfSkillId(builder, _o.Type, _o.SkillId);
	}
}
