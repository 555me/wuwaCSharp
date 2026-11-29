using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveLoadDanmakuConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveDanmakuOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveDanmakuOperationType.Load;
			}
			return (ELiveDanmakuOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DanmakuPoolsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float SendInterval
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int TrackCount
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

	public ELiveDanmakuLinkType LinkType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return ELiveDanmakuLinkType.KeepCurrent;
			}
			return (ELiveDanmakuLinkType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static ILiveLoadDanmakuConfig GetRootAsILiveLoadDanmakuConfig(ByteBuffer _bb)
	{
		return GetRootAsILiveLoadDanmakuConfig(_bb, default);
	}

	public static ILiveLoadDanmakuConfig GetRootAsILiveLoadDanmakuConfig(ByteBuffer _bb, ILiveLoadDanmakuConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveLoadDanmakuConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ILiveDanmakuPool? DanmakuPools(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ILiveDanmakuPool).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILiveLoadDanmakuConfig> CreateILiveLoadDanmakuConfig(FlatBufferBuilder builder, ELiveDanmakuOperationType Type = ELiveDanmakuOperationType.Load, VectorOffset DanmakuPoolsOffset = default(VectorOffset), float SendInterval = 0f, int TrackCount = 0, ELiveDanmakuLinkType LinkType = ELiveDanmakuLinkType.KeepCurrent, byte NullMask = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddTrackCount(builder, TrackCount);
		AddSendInterval(builder, SendInterval);
		AddDanmakuPools(builder, DanmakuPoolsOffset);
		AddNullMask(builder, NullMask);
		AddLinkType(builder, LinkType);
		AddType(builder, Type);
		return EndILiveLoadDanmakuConfig(builder);
	}

	public static void StartILiveLoadDanmakuConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveDanmakuOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDanmakuPools(FlatBufferBuilder builder, VectorOffset danmakuPoolsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, danmakuPoolsOffset.Value, 0);
	}

	public static VectorOffset CreateDanmakuPoolsVector(FlatBufferBuilder builder, Offset<ILiveDanmakuPool>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDanmakuPoolsVectorBlock(FlatBufferBuilder builder, Offset<ILiveDanmakuPool>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILiveDanmakuPool>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDanmakuPoolsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILiveDanmakuPool>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILiveDanmakuPool>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDanmakuPoolsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILiveDanmakuPool>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDanmakuPoolsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSendInterval(FlatBufferBuilder builder, float sendInterval)
	{
		builder.AddFloat(2, sendInterval, 0.0);
	}

	public static void AddTrackCount(FlatBufferBuilder builder, int trackCount)
	{
		builder.AddInt(3, trackCount, 0);
	}

	public static void AddLinkType(FlatBufferBuilder builder, ELiveDanmakuLinkType linkType)
	{
		builder.AddByte(4, (byte)linkType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ILiveLoadDanmakuConfig> EndILiveLoadDanmakuConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveLoadDanmakuConfig>(builder.EndTable());
	}

	public ILiveLoadDanmakuConfigT UnPack()
	{
		ILiveLoadDanmakuConfigT liveLoadDanmakuConfigT = new ILiveLoadDanmakuConfigT();
		UnPackTo(liveLoadDanmakuConfigT);
		return liveLoadDanmakuConfigT;
	}

	public void UnPackTo(ILiveLoadDanmakuConfigT _o)
	{
		_o.Type = Type;
		_o.DanmakuPools = new List<ILiveDanmakuPoolT>();
		for (int i = 0; i < DanmakuPoolsLength; i++)
		{
			_o.DanmakuPools.Add(DanmakuPools(i).HasValue ? DanmakuPools(i).Value.UnPack() : null);
		}
		_o.SendInterval = SendInterval;
		_o.TrackCount = TrackCount;
		_o.LinkType = LinkType;
		_o.NullMask = NullMask;
	}

	public static Offset<ILiveLoadDanmakuConfig> Pack(FlatBufferBuilder builder, ILiveLoadDanmakuConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset danmakuPoolsOffset = default;
		if (_o.DanmakuPools != null)
		{
			Offset<ILiveDanmakuPool>[] array = new Offset<ILiveDanmakuPool>[_o.DanmakuPools.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ILiveDanmakuPool.Pack(builder, _o.DanmakuPools[i]);
			}
			danmakuPoolsOffset = CreateDanmakuPoolsVector(builder, array);
		}
		return CreateILiveLoadDanmakuConfig(builder, _o.Type, danmakuPoolsOffset, _o.SendInterval, _o.TrackCount, _o.LinkType, _o.NullMask);
	}
}
