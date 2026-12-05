using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IAtomicProcessStoveCoreFall : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAtomicProcess Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAtomicProcess.StoveCoreFall;
			}
			return (EAtomicProcess)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineEntityIdsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAtomicProcessStoveCoreFall GetRootAsIAtomicProcessStoveCoreFall(ByteBuffer _bb)
	{
		return GetRootAsIAtomicProcessStoveCoreFall(_bb, default);
	}

	public static IAtomicProcessStoveCoreFall GetRootAsIAtomicProcessStoveCoreFall(ByteBuffer _bb, IAtomicProcessStoveCoreFall obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAtomicProcessStoveCoreFall __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int SplineEntityIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSplineEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetSplineEntityIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IAtomicProcessStoveCoreFall> CreateIAtomicProcessStoveCoreFall(FlatBufferBuilder builder, EAtomicProcess Type = EAtomicProcess.StoveCoreFall, VectorOffset SplineEntityIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSplineEntityIds(builder, SplineEntityIdsOffset);
		AddType(builder, Type);
		return EndIAtomicProcessStoveCoreFall(builder);
	}

	public static void StartIAtomicProcessStoveCoreFall(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAtomicProcess type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSplineEntityIds(FlatBufferBuilder builder, VectorOffset splineEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, splineEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateSplineEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSplineEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSplineEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSplineEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSplineEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IAtomicProcessStoveCoreFall> EndIAtomicProcessStoveCoreFall(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAtomicProcessStoveCoreFall>(builder.EndTable());
	}

	public IAtomicProcessStoveCoreFallT UnPack()
	{
		IAtomicProcessStoveCoreFallT atomicProcessStoveCoreFallT = new IAtomicProcessStoveCoreFallT();
		UnPackTo(atomicProcessStoveCoreFallT);
		return atomicProcessStoveCoreFallT;
	}

	public void UnPackTo(IAtomicProcessStoveCoreFallT _o)
	{
		_o.Type = Type;
		_o.SplineEntityIds = new List<int>();
		for (int i = 0; i < SplineEntityIdsLength; i++)
		{
			_o.SplineEntityIds.Add(SplineEntityIds(i));
		}
	}

	public static Offset<IAtomicProcessStoveCoreFall> Pack(FlatBufferBuilder builder, IAtomicProcessStoveCoreFallT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset splineEntityIdsOffset = default;
		if (_o.SplineEntityIds != null)
		{
			int[] data = _o.SplineEntityIds.ToArray();
			splineEntityIdsOffset = CreateSplineEntityIdsVector(builder, data);
		}
		return CreateIAtomicProcessStoveCoreFall(builder, _o.Type, splineEntityIdsOffset);
	}
}
