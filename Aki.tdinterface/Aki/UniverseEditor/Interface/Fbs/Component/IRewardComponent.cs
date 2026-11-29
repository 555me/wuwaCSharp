using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRewardComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int RewardId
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

	public ERewardType RewardType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ERewardType.Nearby;
			}
			return (ERewardType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDropEvent DropOnEvent
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EDropEvent.All;
			}
			return (EDropEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IRewardRefreshConfig? RefreshConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IRewardRefreshConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int RewardIdListLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IRewardComponent GetRootAsIRewardComponent(ByteBuffer _bb)
	{
		return GetRootAsIRewardComponent(_bb, default);
	}

	public static IRewardComponent GetRootAsIRewardComponent(ByteBuffer _bb, IRewardComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRewardComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RewardIdList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRewardIdListBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetRewardIdListArray()
	{
		return __p.__vector_as_array<int>(14);
	}

	public static Offset<IRewardComponent> CreateIRewardComponent(FlatBufferBuilder builder, bool Disabled = false, int RewardId = 0, ERewardType RewardType = ERewardType.Nearby, EDropEvent DropOnEvent = EDropEvent.All, Offset<IRewardRefreshConfig> RefreshConfigOffset = default(Offset<IRewardRefreshConfig>), VectorOffset RewardIdListOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddRewardIdList(builder, RewardIdListOffset);
		AddRefreshConfig(builder, RefreshConfigOffset);
		AddRewardId(builder, RewardId);
		AddNullMask(builder, NullMask);
		AddDropOnEvent(builder, DropOnEvent);
		AddRewardType(builder, RewardType);
		AddDisabled(builder, Disabled);
		return EndIRewardComponent(builder);
	}

	public static void StartIRewardComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddRewardId(FlatBufferBuilder builder, int rewardId)
	{
		builder.AddInt(1, rewardId, 0);
	}

	public static void AddRewardType(FlatBufferBuilder builder, ERewardType rewardType)
	{
		builder.AddByte(2, (byte)rewardType, (byte)0);
	}

	public static void AddDropOnEvent(FlatBufferBuilder builder, EDropEvent dropOnEvent)
	{
		builder.AddByte(3, (byte)dropOnEvent, (byte)0);
	}

	public static void AddRefreshConfig(FlatBufferBuilder builder, Offset<IRewardRefreshConfig> refreshConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, refreshConfigOffset.Value, 0);
	}

	public static void AddRewardIdList(FlatBufferBuilder builder, VectorOffset rewardIdListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, rewardIdListOffset.Value, 0);
	}

	public static VectorOffset CreateRewardIdListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardIdListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardIdListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardIdListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRewardIdListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IRewardComponent> EndIRewardComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRewardComponent>(builder.EndTable());
	}

	public IRewardComponentT UnPack()
	{
		IRewardComponentT rewardComponentT = new IRewardComponentT();
		UnPackTo(rewardComponentT);
		return rewardComponentT;
	}

	public void UnPackTo(IRewardComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.RewardId = RewardId;
		_o.RewardType = RewardType;
		_o.DropOnEvent = DropOnEvent;
		_o.RefreshConfig = (RefreshConfig.HasValue ? RefreshConfig.Value.UnPack() : null);
		_o.RewardIdList = new List<int>();
		for (int i = 0; i < RewardIdListLength; i++)
		{
			_o.RewardIdList.Add(RewardIdList(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IRewardComponent> Pack(FlatBufferBuilder builder, IRewardComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IRewardRefreshConfig> refreshConfigOffset = ((_o.RefreshConfig == null) ? default(Offset<IRewardRefreshConfig>) : IRewardRefreshConfig.Pack(builder, _o.RefreshConfig));
		VectorOffset rewardIdListOffset = default;
		if (_o.RewardIdList != null)
		{
			int[] data = _o.RewardIdList.ToArray();
			rewardIdListOffset = CreateRewardIdListVector(builder, data);
		}
		return CreateIRewardComponent(builder, _o.Disabled, _o.RewardId, _o.RewardType, _o.DropOnEvent, refreshConfigOffset, rewardIdListOffset, _o.NullMask);
	}
}
