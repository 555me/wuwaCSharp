using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetWeatherLockState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELockState LockState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELockState.Lock;
			}
			return (ELockState)__p.bb.Get(num + __p.bb_pos);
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

	public static ISetWeatherLockState GetRootAsISetWeatherLockState(ByteBuffer _bb)
	{
		return GetRootAsISetWeatherLockState(_bb, default);
	}

	public static ISetWeatherLockState GetRootAsISetWeatherLockState(ByteBuffer _bb, ISetWeatherLockState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetWeatherLockState __assign(int _i, ByteBuffer _bb)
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

	public static Offset<ISetWeatherLockState> CreateISetWeatherLockState(FlatBufferBuilder builder, ELockState LockState = ELockState.Lock, VectorOffset AreaIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAreaIds(builder, AreaIdsOffset);
		AddNullMask(builder, NullMask);
		AddLockState(builder, LockState);
		return EndISetWeatherLockState(builder);
	}

	public static void StartISetWeatherLockState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddLockState(FlatBufferBuilder builder, ELockState lockState)
	{
		builder.AddByte(0, (byte)lockState, (byte)0);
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

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISetWeatherLockState> EndISetWeatherLockState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetWeatherLockState>(builder.EndTable());
	}

	public ISetWeatherLockStateT UnPack()
	{
		ISetWeatherLockStateT setWeatherLockStateT = new ISetWeatherLockStateT();
		UnPackTo(setWeatherLockStateT);
		return setWeatherLockStateT;
	}

	public void UnPackTo(ISetWeatherLockStateT _o)
	{
		_o.LockState = LockState;
		_o.AreaIds = new List<int>();
		for (int i = 0; i < AreaIdsLength; i++)
		{
			_o.AreaIds.Add(AreaIds(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISetWeatherLockState> Pack(FlatBufferBuilder builder, ISetWeatherLockStateT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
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
		return CreateISetWeatherLockState(builder, _o.LockState, areaIdsOffset, _o.NullMask);
	}
}
