using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHonamiStoryReceiveCorruptedChestReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Cost
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CostGroup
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

	public string ChangeSelfEntityStateAfterReceived
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHonamiStoryReceiveCorruptedChestReward GetRootAsIHonamiStoryReceiveCorruptedChestReward(ByteBuffer _bb)
	{
		return GetRootAsIHonamiStoryReceiveCorruptedChestReward(_bb, default);
	}

	public static IHonamiStoryReceiveCorruptedChestReward GetRootAsIHonamiStoryReceiveCorruptedChestReward(ByteBuffer _bb, IHonamiStoryReceiveCorruptedChestReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHonamiStoryReceiveCorruptedChestReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetChangeSelfEntityStateAfterReceivedBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetChangeSelfEntityStateAfterReceivedArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IHonamiStoryReceiveCorruptedChestReward> CreateIHonamiStoryReceiveCorruptedChestReward(FlatBufferBuilder builder, int Cost = 0, int CostGroup = 0, StringOffset ChangeSelfEntityStateAfterReceivedOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddChangeSelfEntityStateAfterReceived(builder, ChangeSelfEntityStateAfterReceivedOffset);
		AddCostGroup(builder, CostGroup);
		AddCost(builder, Cost);
		AddNullMask(builder, NullMask);
		return EndIHonamiStoryReceiveCorruptedChestReward(builder);
	}

	public static void StartIHonamiStoryReceiveCorruptedChestReward(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddCost(FlatBufferBuilder builder, int cost)
	{
		builder.AddInt(0, cost, 0);
	}

	public static void AddCostGroup(FlatBufferBuilder builder, int costGroup)
	{
		builder.AddInt(1, costGroup, 0);
	}

	public static void AddChangeSelfEntityStateAfterReceived(FlatBufferBuilder builder, StringOffset changeSelfEntityStateAfterReceivedOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, changeSelfEntityStateAfterReceivedOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IHonamiStoryReceiveCorruptedChestReward> EndIHonamiStoryReceiveCorruptedChestReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHonamiStoryReceiveCorruptedChestReward>(builder.EndTable());
	}

	public IHonamiStoryReceiveCorruptedChestRewardT UnPack()
	{
		IHonamiStoryReceiveCorruptedChestRewardT honamiStoryReceiveCorruptedChestRewardT = new IHonamiStoryReceiveCorruptedChestRewardT();
		UnPackTo(honamiStoryReceiveCorruptedChestRewardT);
		return honamiStoryReceiveCorruptedChestRewardT;
	}

	public void UnPackTo(IHonamiStoryReceiveCorruptedChestRewardT _o)
	{
		_o.Cost = Cost;
		_o.CostGroup = CostGroup;
		_o.ChangeSelfEntityStateAfterReceived = ChangeSelfEntityStateAfterReceived;
		_o.NullMask = NullMask;
	}

	public static Offset<IHonamiStoryReceiveCorruptedChestReward> Pack(FlatBufferBuilder builder, IHonamiStoryReceiveCorruptedChestRewardT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset changeSelfEntityStateAfterReceivedOffset = ((_o.ChangeSelfEntityStateAfterReceived == null) ? default(StringOffset) : builder.CreateString(_o.ChangeSelfEntityStateAfterReceived));
		return CreateIHonamiStoryReceiveCorruptedChestReward(builder, _o.Cost, _o.CostGroup, changeSelfEntityStateAfterReceivedOffset, _o.NullMask);
	}
}
