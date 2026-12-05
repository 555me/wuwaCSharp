using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcNewSplineStopTarget : IFlatbufferObject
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

	public static INpcNewSplineStopTarget GetRootAsINpcNewSplineStopTarget(ByteBuffer _bb)
	{
		return GetRootAsINpcNewSplineStopTarget(_bb, default);
	}

	public static INpcNewSplineStopTarget GetRootAsINpcNewSplineStopTarget(ByteBuffer _bb, INpcNewSplineStopTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcNewSplineStopTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcNewSplineStopTarget> CreateINpcNewSplineStopTarget(FlatBufferBuilder builder, ENewSplineMoveTargetType Type = ENewSplineMoveTargetType.Player, int NpcId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNpcId(builder, NpcId);
		AddType(builder, Type);
		return EndINpcNewSplineStopTarget(builder);
	}

	public static void StartINpcNewSplineStopTarget(FlatBufferBuilder builder)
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

	public static Offset<INpcNewSplineStopTarget> EndINpcNewSplineStopTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcNewSplineStopTarget>(builder.EndTable());
	}

	public INpcNewSplineStopTargetT UnPack()
	{
		INpcNewSplineStopTargetT npcNewSplineStopTargetT = new INpcNewSplineStopTargetT();
		UnPackTo(npcNewSplineStopTargetT);
		return npcNewSplineStopTargetT;
	}

	public void UnPackTo(INpcNewSplineStopTargetT _o)
	{
		_o.Type = Type;
		_o.NpcId = NpcId;
	}

	public static Offset<INpcNewSplineStopTarget> Pack(FlatBufferBuilder builder, INpcNewSplineStopTargetT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcNewSplineStopTarget(builder, _o.Type, _o.NpcId);
	}
}
