using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcHitShow : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string HitMontage
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IBubbleIndex? HitBubble
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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

	public static INpcHitShow GetRootAsINpcHitShow(ByteBuffer _bb)
	{
		return GetRootAsINpcHitShow(_bb, default);
	}

	public static INpcHitShow GetRootAsINpcHitShow(ByteBuffer _bb, INpcHitShow obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcHitShow __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetHitMontageBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetHitMontageArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<INpcHitShow> CreateINpcHitShow(FlatBufferBuilder builder, StringOffset HitMontageOffset = default(StringOffset), Offset<IBubbleIndex> HitBubbleOffset = default(Offset<IBubbleIndex>), int BubbleRate = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBubbleRate(builder, BubbleRate);
		AddHitBubble(builder, HitBubbleOffset);
		AddHitMontage(builder, HitMontageOffset);
		return EndINpcHitShow(builder);
	}

	public static void StartINpcHitShow(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddHitMontage(FlatBufferBuilder builder, StringOffset hitMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, hitMontageOffset.Value, 0);
	}

	public static void AddHitBubble(FlatBufferBuilder builder, Offset<IBubbleIndex> hitBubbleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, hitBubbleOffset.Value, 0);
	}

	public static void AddBubbleRate(FlatBufferBuilder builder, int bubbleRate)
	{
		builder.AddInt(2, bubbleRate, 0);
	}

	public static Offset<INpcHitShow> EndINpcHitShow(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcHitShow>(builder.EndTable());
	}

	public INpcHitShowT UnPack()
	{
		INpcHitShowT npcHitShowT = new INpcHitShowT();
		UnPackTo(npcHitShowT);
		return npcHitShowT;
	}

	public void UnPackTo(INpcHitShowT _o)
	{
		_o.HitMontage = HitMontage;
		_o.HitBubble = (HitBubble.HasValue ? HitBubble.Value.UnPack() : null);
		_o.BubbleRate = BubbleRate;
	}

	public static Offset<INpcHitShow> Pack(FlatBufferBuilder builder, INpcHitShowT _o)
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
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset hitMontageOffset = ((_o.HitMontage == null) ? default(StringOffset) : builder.CreateString(_o.HitMontage));
		Offset<IBubbleIndex> hitBubbleOffset = ((_o.HitBubble == null) ? default(Offset<IBubbleIndex>) : IBubbleIndex.Pack(builder, _o.HitBubble));
		return CreateINpcHitShow(builder, hitMontageOffset, hitBubbleOffset, _o.BubbleRate);
	}
}
