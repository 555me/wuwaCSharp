using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcPerformBubble : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IBubbleIndex? Bubble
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

	public int Rate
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

	public static INpcPerformBubble GetRootAsINpcPerformBubble(ByteBuffer _bb)
	{
		return GetRootAsINpcPerformBubble(_bb, default);
	}

	public static INpcPerformBubble GetRootAsINpcPerformBubble(ByteBuffer _bb, INpcPerformBubble obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcPerformBubble __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcPerformBubble> CreateINpcPerformBubble(FlatBufferBuilder builder, Offset<IBubbleIndex> BubbleOffset = default(Offset<IBubbleIndex>), int Rate = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRate(builder, Rate);
		AddBubble(builder, BubbleOffset);
		return EndINpcPerformBubble(builder);
	}

	public static void StartINpcPerformBubble(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddBubble(FlatBufferBuilder builder, Offset<IBubbleIndex> bubbleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, bubbleOffset.Value, 0);
	}

	public static void AddRate(FlatBufferBuilder builder, int rate)
	{
		builder.AddInt(1, rate, 0);
	}

	public static Offset<INpcPerformBubble> EndINpcPerformBubble(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcPerformBubble>(builder.EndTable());
	}

	public INpcPerformBubbleT UnPack()
	{
		INpcPerformBubbleT npcPerformBubbleT = new INpcPerformBubbleT();
		UnPackTo(npcPerformBubbleT);
		return npcPerformBubbleT;
	}

	public void UnPackTo(INpcPerformBubbleT _o)
	{
		_o.Bubble = (Bubble.HasValue ? Bubble.Value.UnPack() : null);
		_o.Rate = Rate;
	}

	public static Offset<INpcPerformBubble> Pack(FlatBufferBuilder builder, INpcPerformBubbleT _o)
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
		Offset<IBubbleIndex> bubbleOffset = ((_o.Bubble == null) ? default(Offset<IBubbleIndex>) : IBubbleIndex.Pack(builder, _o.Bubble));
		return CreateINpcPerformBubble(builder, bubbleOffset, _o.Rate);
	}
}
