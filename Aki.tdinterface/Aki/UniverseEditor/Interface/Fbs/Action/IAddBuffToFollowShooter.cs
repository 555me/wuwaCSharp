using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAddBuffToFollowShooter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BuffIdsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FollowShooterId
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IAddBuffToFollowShooter GetRootAsIAddBuffToFollowShooter(ByteBuffer _bb)
	{
		return GetRootAsIAddBuffToFollowShooter(_bb, default);
	}

	public static IAddBuffToFollowShooter GetRootAsIAddBuffToFollowShooter(ByteBuffer _bb, IAddBuffToFollowShooter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAddBuffToFollowShooter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long BuffIds(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetBuffIdsBytes()
	{
		return __p.__vector_as_span<long>(4, 8);
	}

	public long[] GetBuffIdsArray()
	{
		return __p.__vector_as_array<long>(4);
	}

	public static Offset<IAddBuffToFollowShooter> CreateIAddBuffToFollowShooter(FlatBufferBuilder builder, VectorOffset BuffIdsOffset = default(VectorOffset), int FollowShooterId = 0, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFollowShooterId(builder, FollowShooterId);
		AddBuffIds(builder, BuffIdsOffset);
		AddNullMask(builder, NullMask);
		return EndIAddBuffToFollowShooter(builder);
	}

	public static void StartIAddBuffToFollowShooter(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddBuffIds(FlatBufferBuilder builder, VectorOffset buffIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, buffIdsOffset.Value, 0);
	}

	public static VectorOffset CreateBuffIdsVector(FlatBufferBuilder builder, long[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddLong(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdsVectorBlock(FlatBufferBuilder builder, long[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<long> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Count, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<long>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBuffIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(8, numElems, 8);
	}

	public static void AddFollowShooterId(FlatBufferBuilder builder, int followShooterId)
	{
		builder.AddInt(1, followShooterId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IAddBuffToFollowShooter> EndIAddBuffToFollowShooter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAddBuffToFollowShooter>(builder.EndTable());
	}

	public IAddBuffToFollowShooterT UnPack()
	{
		IAddBuffToFollowShooterT addBuffToFollowShooterT = new IAddBuffToFollowShooterT();
		UnPackTo(addBuffToFollowShooterT);
		return addBuffToFollowShooterT;
	}

	public void UnPackTo(IAddBuffToFollowShooterT _o)
	{
		_o.BuffIds = new List<long>();
		for (int i = 0; i < BuffIdsLength; i++)
		{
			_o.BuffIds.Add(BuffIds(i));
		}
		_o.FollowShooterId = FollowShooterId;
		_o.NullMask = NullMask;
	}

	public static Offset<IAddBuffToFollowShooter> Pack(FlatBufferBuilder builder, IAddBuffToFollowShooterT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset buffIdsOffset = default;
		if (_o.BuffIds != null)
		{
			long[] data = _o.BuffIds.ToArray();
			buffIdsOffset = CreateBuffIdsVector(builder, data);
		}
		return CreateIAddBuffToFollowShooter(builder, buffIdsOffset, _o.FollowShooterId, _o.NullMask);
	}
}
