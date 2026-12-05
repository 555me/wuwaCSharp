using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcNewSplineMoveTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENewSplineMoveTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENewSplineMoveTargetType.Player;
			}
			return (ENewSplineMoveTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int NpcId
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

	public static INpcNewSplineMoveTarget GetRootAsINpcNewSplineMoveTarget(ByteBuffer _bb)
	{
		return GetRootAsINpcNewSplineMoveTarget(_bb, default);
	}

	public static INpcNewSplineMoveTarget GetRootAsINpcNewSplineMoveTarget(ByteBuffer _bb, INpcNewSplineMoveTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcNewSplineMoveTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcNewSplineMoveTarget> CreateINpcNewSplineMoveTarget(FlatBufferBuilder builder, ENewSplineMoveTargetType Type = ENewSplineMoveTargetType.Player, int NpcId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNpcId(builder, NpcId);
		AddType(builder, Type);
		return EndINpcNewSplineMoveTarget(builder);
	}

	public static void StartINpcNewSplineMoveTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ENewSplineMoveTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddNpcId(FlatBufferBuilder builder, int npcId)
	{
		builder.AddInt(1, npcId, 0);
	}

	public static Offset<INpcNewSplineMoveTarget> EndINpcNewSplineMoveTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcNewSplineMoveTarget>(builder.EndTable());
	}

	public INpcNewSplineMoveTargetT UnPack()
	{
		INpcNewSplineMoveTargetT npcNewSplineMoveTargetT = new INpcNewSplineMoveTargetT();
		UnPackTo(npcNewSplineMoveTargetT);
		return npcNewSplineMoveTargetT;
	}

	public void UnPackTo(INpcNewSplineMoveTargetT _o)
	{
		_o.Type = Type;
		_o.NpcId = NpcId;
	}

	public static Offset<INpcNewSplineMoveTarget> Pack(FlatBufferBuilder builder, INpcNewSplineMoveTargetT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcNewSplineMoveTarget(builder, _o.Type, _o.NpcId);
	}
}
