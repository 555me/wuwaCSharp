using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBubbleRangeCylinderConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IBubbleCylinderConfig? InnerConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IBubbleCylinderConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IBubbleCylinderConfig? OuterConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IBubbleCylinderConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBubbleRangeCylinderConfig GetRootAsIBubbleRangeCylinderConfig(ByteBuffer _bb)
	{
		return GetRootAsIBubbleRangeCylinderConfig(_bb, default);
	}

	public static IBubbleRangeCylinderConfig GetRootAsIBubbleRangeCylinderConfig(ByteBuffer _bb, IBubbleRangeCylinderConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBubbleRangeCylinderConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBubbleRangeCylinderConfig> CreateIBubbleRangeCylinderConfig(FlatBufferBuilder builder, Offset<IBubbleCylinderConfig> InnerConfigOffset = default(Offset<IBubbleCylinderConfig>), Offset<IBubbleCylinderConfig> OuterConfigOffset = default(Offset<IBubbleCylinderConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOuterConfig(builder, OuterConfigOffset);
		AddInnerConfig(builder, InnerConfigOffset);
		return EndIBubbleRangeCylinderConfig(builder);
	}

	public static void StartIBubbleRangeCylinderConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddInnerConfig(FlatBufferBuilder builder, Offset<IBubbleCylinderConfig> innerConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, innerConfigOffset.Value, 0);
	}

	public static void AddOuterConfig(FlatBufferBuilder builder, Offset<IBubbleCylinderConfig> outerConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, outerConfigOffset.Value, 0);
	}

	public static Offset<IBubbleRangeCylinderConfig> EndIBubbleRangeCylinderConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBubbleRangeCylinderConfig>(builder.EndTable());
	}

	public IBubbleRangeCylinderConfigT UnPack()
	{
		IBubbleRangeCylinderConfigT bubbleRangeCylinderConfigT = new IBubbleRangeCylinderConfigT();
		UnPackTo(bubbleRangeCylinderConfigT);
		return bubbleRangeCylinderConfigT;
	}

	public void UnPackTo(IBubbleRangeCylinderConfigT _o)
	{
		_o.InnerConfig = (InnerConfig.HasValue ? InnerConfig.Value.UnPack() : null);
		_o.OuterConfig = (OuterConfig.HasValue ? OuterConfig.Value.UnPack() : null);
	}

	public static Offset<IBubbleRangeCylinderConfig> Pack(FlatBufferBuilder builder, IBubbleRangeCylinderConfigT _o)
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
		Offset<IBubbleCylinderConfig> innerConfigOffset = ((_o.InnerConfig == null) ? default(Offset<IBubbleCylinderConfig>) : IBubbleCylinderConfig.Pack(builder, _o.InnerConfig));
		Offset<IBubbleCylinderConfig> outerConfigOffset = ((_o.OuterConfig == null) ? default(Offset<IBubbleCylinderConfig>) : IBubbleCylinderConfig.Pack(builder, _o.OuterConfig));
		return CreateIBubbleRangeCylinderConfig(builder, innerConfigOffset, outerConfigOffset);
	}
}
