using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcFollowConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPerformerRangeBoundaryActionTrigger? PerformerWhenEnter
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPerformerRangeBoundaryActionTrigger).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPerformerRangeBoundaryActionTrigger? PerformerWhenExit
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPerformerRangeBoundaryActionTrigger).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcFollowConfig GetRootAsINpcFollowConfig(ByteBuffer _bb)
	{
		return GetRootAsINpcFollowConfig(_bb, default);
	}

	public static INpcFollowConfig GetRootAsINpcFollowConfig(ByteBuffer _bb, INpcFollowConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcFollowConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcFollowConfig> CreateINpcFollowConfig(FlatBufferBuilder builder, Offset<IPerformerRangeBoundaryActionTrigger> PerformerWhenEnterOffset = default(Offset<IPerformerRangeBoundaryActionTrigger>), Offset<IPerformerRangeBoundaryActionTrigger> PerformerWhenExitOffset = default(Offset<IPerformerRangeBoundaryActionTrigger>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPerformerWhenExit(builder, PerformerWhenExitOffset);
		AddPerformerWhenEnter(builder, PerformerWhenEnterOffset);
		return EndINpcFollowConfig(builder);
	}

	public static void StartINpcFollowConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPerformerWhenEnter(FlatBufferBuilder builder, Offset<IPerformerRangeBoundaryActionTrigger> performerWhenEnterOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, performerWhenEnterOffset.Value, 0);
	}

	public static void AddPerformerWhenExit(FlatBufferBuilder builder, Offset<IPerformerRangeBoundaryActionTrigger> performerWhenExitOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, performerWhenExitOffset.Value, 0);
	}

	public static Offset<INpcFollowConfig> EndINpcFollowConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcFollowConfig>(builder.EndTable());
	}

	public INpcFollowConfigT UnPack()
	{
		INpcFollowConfigT npcFollowConfigT = new INpcFollowConfigT();
		UnPackTo(npcFollowConfigT);
		return npcFollowConfigT;
	}

	public void UnPackTo(INpcFollowConfigT _o)
	{
		_o.PerformerWhenEnter = (PerformerWhenEnter.HasValue ? PerformerWhenEnter.Value.UnPack() : null);
		_o.PerformerWhenExit = (PerformerWhenExit.HasValue ? PerformerWhenExit.Value.UnPack() : null);
	}

	public static Offset<INpcFollowConfig> Pack(FlatBufferBuilder builder, INpcFollowConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPerformerRangeBoundaryActionTrigger> performerWhenEnterOffset = ((_o.PerformerWhenEnter == null) ? default(Offset<IPerformerRangeBoundaryActionTrigger>) : IPerformerRangeBoundaryActionTrigger.Pack(builder, _o.PerformerWhenEnter));
		Offset<IPerformerRangeBoundaryActionTrigger> performerWhenExitOffset = ((_o.PerformerWhenExit == null) ? default(Offset<IPerformerRangeBoundaryActionTrigger>) : IPerformerRangeBoundaryActionTrigger.Pack(builder, _o.PerformerWhenExit));
		return CreateINpcFollowConfig(builder, performerWhenEnterOffset, performerWhenExitOffset);
	}
}
