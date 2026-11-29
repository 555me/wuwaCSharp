using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBubbleData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IBubbleIndex? FlowIndex
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IBubbleIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int WaitTime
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

	public static IBubbleData GetRootAsIBubbleData(ByteBuffer _bb)
	{
		return GetRootAsIBubbleData(_bb, default);
	}

	public static IBubbleData GetRootAsIBubbleData(ByteBuffer _bb, IBubbleData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBubbleData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBubbleData> CreateIBubbleData(FlatBufferBuilder builder, Offset<IBubbleIndex> FlowIndexOffset = default(Offset<IBubbleIndex>), int WaitTime = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddWaitTime(builder, WaitTime);
		AddFlowIndex(builder, FlowIndexOffset);
		return EndIBubbleData(builder);
	}

	public static void StartIBubbleData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFlowIndex(FlatBufferBuilder builder, Offset<IBubbleIndex> flowIndexOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, flowIndexOffset.Value, 0);
	}

	public static void AddWaitTime(FlatBufferBuilder builder, int waitTime)
	{
		builder.AddInt(1, waitTime, 0);
	}

	public static Offset<IBubbleData> EndIBubbleData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBubbleData>(builder.EndTable());
	}

	public IBubbleDataT UnPack()
	{
		IBubbleDataT bubbleDataT = new IBubbleDataT();
		UnPackTo(bubbleDataT);
		return bubbleDataT;
	}

	public void UnPackTo(IBubbleDataT _o)
	{
		_o.FlowIndex = (FlowIndex.HasValue ? FlowIndex.Value.UnPack() : null);
		_o.WaitTime = WaitTime;
	}

	public static Offset<IBubbleData> Pack(FlatBufferBuilder builder, IBubbleDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IBubbleIndex> flowIndexOffset = ((_o.FlowIndex == null) ? default(Offset<IBubbleIndex>) : IBubbleIndex.Pack(builder, _o.FlowIndex));
		return CreateIBubbleData(builder, flowIndexOffset, _o.WaitTime);
	}
}
