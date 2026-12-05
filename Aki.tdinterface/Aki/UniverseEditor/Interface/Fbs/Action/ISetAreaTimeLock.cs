using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetAreaTimeLock : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetAreaTime Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetAreaTime.Lock;
			}
			return (ESetAreaTime)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AreaIdsLength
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

	public IFixedTime? LockTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IFixedTime).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetAreaTimeLock GetRootAsISetAreaTimeLock(ByteBuffer _bb)
	{
		return GetRootAsISetAreaTimeLock(_bb, default);
	}

	public static ISetAreaTimeLock GetRootAsISetAreaTimeLock(ByteBuffer _bb, ISetAreaTimeLock obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetAreaTimeLock __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int AreaIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAreaIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetAreaIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<ISetAreaTimeLock> CreateISetAreaTimeLock(FlatBufferBuilder builder, ESetAreaTime Type = ESetAreaTime.Lock, VectorOffset AreaIdsOffset = default(VectorOffset), Offset<IFixedTime> LockTimeOffset = default(Offset<IFixedTime>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLockTime(builder, LockTimeOffset);
		AddAreaIds(builder, AreaIdsOffset);
		AddType(builder, Type);
		return EndISetAreaTimeLock(builder);
	}

	public static void StartISetAreaTimeLock(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESetAreaTime type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAreaIds(FlatBufferBuilder builder, VectorOffset areaIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, areaIdsOffset.Value, 0);
	}

	public static VectorOffset CreateAreaIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAreaIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLockTime(FlatBufferBuilder builder, Offset<IFixedTime> lockTimeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, lockTimeOffset.Value, 0);
	}

	public static Offset<ISetAreaTimeLock> EndISetAreaTimeLock(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetAreaTimeLock>(builder.EndTable());
	}

	public ISetAreaTimeLockT UnPack()
	{
		ISetAreaTimeLockT setAreaTimeLockT = new ISetAreaTimeLockT();
		UnPackTo(setAreaTimeLockT);
		return setAreaTimeLockT;
	}

	public void UnPackTo(ISetAreaTimeLockT _o)
	{
		_o.Type = Type;
		_o.AreaIds = new List<int>();
		for (int i = 0; i < AreaIdsLength; i++)
		{
			_o.AreaIds.Add(AreaIds(i));
		}
		_o.LockTime = (LockTime.HasValue ? LockTime.Value.UnPack() : null);
	}

	public static Offset<ISetAreaTimeLock> Pack(FlatBufferBuilder builder, ISetAreaTimeLockT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset areaIdsOffset = default;
		if (_o.AreaIds != null)
		{
			int[] data = _o.AreaIds.ToArray();
			areaIdsOffset = CreateAreaIdsVector(builder, data);
		}
		Offset<IFixedTime> lockTimeOffset = ((_o.LockTime == null) ? default(Offset<IFixedTime>) : IFixedTime.Pack(builder, _o.LockTime));
		return CreateISetAreaTimeLock(builder, _o.Type, areaIdsOffset, lockTimeOffset);
	}
}
