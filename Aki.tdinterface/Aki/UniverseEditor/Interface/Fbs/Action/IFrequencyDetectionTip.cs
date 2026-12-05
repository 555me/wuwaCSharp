using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFrequencyDetectionTip : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTipType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return (ECommonTipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICommonTalkMessage? Content
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICommonTalkMessage).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFrequencyDetectionTip GetRootAsIFrequencyDetectionTip(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyDetectionTip(_bb, default);
	}

	public static IFrequencyDetectionTip GetRootAsIFrequencyDetectionTip(ByteBuffer _bb, IFrequencyDetectionTip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyDetectionTip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFrequencyDetectionTip> CreateIFrequencyDetectionTip(FlatBufferBuilder builder, ECommonTipType Type = ECommonTipType.ChallengeCondition, Offset<ICommonTalkMessage> ContentOffset = default(Offset<ICommonTalkMessage>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddContent(builder, ContentOffset);
		AddType(builder, Type);
		return EndIFrequencyDetectionTip(builder);
	}

	public static void StartIFrequencyDetectionTip(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddContent(FlatBufferBuilder builder, Offset<ICommonTalkMessage> contentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, contentOffset.Value, 0);
	}

	public static Offset<IFrequencyDetectionTip> EndIFrequencyDetectionTip(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFrequencyDetectionTip>(builder.EndTable());
	}

	public IFrequencyDetectionTipT UnPack()
	{
		IFrequencyDetectionTipT frequencyDetectionTipT = new IFrequencyDetectionTipT();
		UnPackTo(frequencyDetectionTipT);
		return frequencyDetectionTipT;
	}

	public void UnPackTo(IFrequencyDetectionTipT _o)
	{
		_o.Type = Type;
		_o.Content = (Content.HasValue ? Content.Value.UnPack() : null);
	}

	public static Offset<IFrequencyDetectionTip> Pack(FlatBufferBuilder builder, IFrequencyDetectionTipT _o)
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
		Offset<ICommonTalkMessage> contentOffset = ((_o.Content == null) ? default(Offset<ICommonTalkMessage>) : ICommonTalkMessage.Pack(builder, _o.Content));
		return CreateIFrequencyDetectionTip(builder, _o.Type, contentOffset);
	}
}
