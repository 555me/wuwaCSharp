using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcPerformOnMonsterCloseby : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Range
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IMontageId? Montage
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IBubbleIndex? Bubble
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IBubbleIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int BubbleRate
	{
		get
		{
			int num = __p.__offset(10);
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

	public static INpcPerformOnMonsterCloseby GetRootAsINpcPerformOnMonsterCloseby(ByteBuffer _bb)
	{
		return GetRootAsINpcPerformOnMonsterCloseby(_bb, default);
	}

	public static INpcPerformOnMonsterCloseby GetRootAsINpcPerformOnMonsterCloseby(ByteBuffer _bb, INpcPerformOnMonsterCloseby obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcPerformOnMonsterCloseby __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcPerformOnMonsterCloseby> CreateINpcPerformOnMonsterCloseby(FlatBufferBuilder builder, float Range = 0f, Offset<IMontageId> MontageOffset = default(Offset<IMontageId>), Offset<IBubbleIndex> BubbleOffset = default(Offset<IBubbleIndex>), int BubbleRate = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddBubbleRate(builder, BubbleRate);
		AddBubble(builder, BubbleOffset);
		AddMontage(builder, MontageOffset);
		AddRange(builder, Range);
		return EndINpcPerformOnMonsterCloseby(builder);
	}

	public static void StartINpcPerformOnMonsterCloseby(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddRange(FlatBufferBuilder builder, float range)
	{
		builder.AddFloat(0, range, 0.0);
	}

	public static void AddMontage(FlatBufferBuilder builder, Offset<IMontageId> montageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, montageOffset.Value, 0);
	}

	public static void AddBubble(FlatBufferBuilder builder, Offset<IBubbleIndex> bubbleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, bubbleOffset.Value, 0);
	}

	public static void AddBubbleRate(FlatBufferBuilder builder, int bubbleRate)
	{
		builder.AddInt(3, bubbleRate, 0);
	}

	public static Offset<INpcPerformOnMonsterCloseby> EndINpcPerformOnMonsterCloseby(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcPerformOnMonsterCloseby>(builder.EndTable());
	}

	public INpcPerformOnMonsterClosebyT UnPack()
	{
		INpcPerformOnMonsterClosebyT npcPerformOnMonsterClosebyT = new INpcPerformOnMonsterClosebyT();
		UnPackTo(npcPerformOnMonsterClosebyT);
		return npcPerformOnMonsterClosebyT;
	}

	public void UnPackTo(INpcPerformOnMonsterClosebyT _o)
	{
		_o.Range = Range;
		_o.Montage = (Montage.HasValue ? Montage.Value.UnPack() : null);
		_o.Bubble = (Bubble.HasValue ? Bubble.Value.UnPack() : null);
		_o.BubbleRate = BubbleRate;
	}

	public static Offset<INpcPerformOnMonsterCloseby> Pack(FlatBufferBuilder builder, INpcPerformOnMonsterClosebyT _o)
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMontageId> montageOffset = ((_o.Montage == null) ? default(Offset<IMontageId>) : IMontageId.Pack(builder, _o.Montage));
		Offset<IBubbleIndex> bubbleOffset = ((_o.Bubble == null) ? default(Offset<IBubbleIndex>) : IBubbleIndex.Pack(builder, _o.Bubble));
		return CreateINpcPerformOnMonsterCloseby(builder, _o.Range, montageOffset, bubbleOffset, _o.BubbleRate);
	}
}
