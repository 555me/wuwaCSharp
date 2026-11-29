using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportTransitionWithCenterText : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return (ETeleportTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPlayFlow? CenterTextFlow
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITeleportTransitionWithCenterText GetRootAsITeleportTransitionWithCenterText(ByteBuffer _bb)
	{
		return GetRootAsITeleportTransitionWithCenterText(_bb, default);
	}

	public static ITeleportTransitionWithCenterText GetRootAsITeleportTransitionWithCenterText(ByteBuffer _bb, ITeleportTransitionWithCenterText obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportTransitionWithCenterText __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportTransitionWithCenterText> CreateITeleportTransitionWithCenterText(FlatBufferBuilder builder, ETeleportTransitionType Type = ETeleportTransitionType.PlayMp4, Offset<IPlayFlow> CenterTextFlowOffset = default(Offset<IPlayFlow>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCenterTextFlow(builder, CenterTextFlowOffset);
		AddType(builder, Type);
		return EndITeleportTransitionWithCenterText(builder);
	}

	public static void StartITeleportTransitionWithCenterText(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCenterTextFlow(FlatBufferBuilder builder, Offset<IPlayFlow> centerTextFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, centerTextFlowOffset.Value, 0);
	}

	public static Offset<ITeleportTransitionWithCenterText> EndITeleportTransitionWithCenterText(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportTransitionWithCenterText>(builder.EndTable());
	}

	public ITeleportTransitionWithCenterTextT UnPack()
	{
		ITeleportTransitionWithCenterTextT teleportTransitionWithCenterTextT = new ITeleportTransitionWithCenterTextT();
		UnPackTo(teleportTransitionWithCenterTextT);
		return teleportTransitionWithCenterTextT;
	}

	public void UnPackTo(ITeleportTransitionWithCenterTextT _o)
	{
		_o.Type = Type;
		_o.CenterTextFlow = (CenterTextFlow.HasValue ? CenterTextFlow.Value.UnPack() : null);
	}

	public static Offset<ITeleportTransitionWithCenterText> Pack(FlatBufferBuilder builder, ITeleportTransitionWithCenterTextT _o)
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
		Offset<IPlayFlow> centerTextFlowOffset = ((_o.CenterTextFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.CenterTextFlow));
		return CreateITeleportTransitionWithCenterText(builder, _o.Type, centerTextFlowOffset);
	}
}
