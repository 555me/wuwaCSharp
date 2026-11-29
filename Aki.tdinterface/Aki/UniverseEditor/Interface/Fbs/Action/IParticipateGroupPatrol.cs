using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IParticipateGroupPatrol : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int GroupAiEntityId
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

	public static IParticipateGroupPatrol GetRootAsIParticipateGroupPatrol(ByteBuffer _bb)
	{
		return GetRootAsIParticipateGroupPatrol(_bb, default);
	}

	public static IParticipateGroupPatrol GetRootAsIParticipateGroupPatrol(ByteBuffer _bb, IParticipateGroupPatrol obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IParticipateGroupPatrol __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IParticipateGroupPatrol> CreateIParticipateGroupPatrol(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, int GroupAiEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGroupAiEntityId(builder, GroupAiEntityId);
		AddType(builder, Type);
		return EndIParticipateGroupPatrol(builder);
	}

	public static void StartIParticipateGroupPatrol(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGroupAiEntityId(FlatBufferBuilder builder, int groupAiEntityId)
	{
		builder.AddInt(1, groupAiEntityId, 0);
	}

	public static Offset<IParticipateGroupPatrol> EndIParticipateGroupPatrol(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IParticipateGroupPatrol>(builder.EndTable());
	}

	public IParticipateGroupPatrolT UnPack()
	{
		IParticipateGroupPatrolT participateGroupPatrolT = new IParticipateGroupPatrolT();
		UnPackTo(participateGroupPatrolT);
		return participateGroupPatrolT;
	}

	public void UnPackTo(IParticipateGroupPatrolT _o)
	{
		_o.Type = Type;
		_o.GroupAiEntityId = GroupAiEntityId;
	}

	public static Offset<IParticipateGroupPatrol> Pack(FlatBufferBuilder builder, IParticipateGroupPatrolT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIParticipateGroupPatrol(builder, _o.Type, _o.GroupAiEntityId);
	}
}
