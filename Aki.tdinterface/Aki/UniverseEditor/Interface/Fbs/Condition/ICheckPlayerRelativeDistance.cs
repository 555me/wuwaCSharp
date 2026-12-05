using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerRelativeDistance : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetEntityId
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

	public int ValidDistanceRangesLength
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ICheckPlayerRelativeDistance GetRootAsICheckPlayerRelativeDistance(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerRelativeDistance(_bb, default);
	}

	public static ICheckPlayerRelativeDistance GetRootAsICheckPlayerRelativeDistance(ByteBuffer _bb, ICheckPlayerRelativeDistance obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerRelativeDistance __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDistanceRange? ValidDistanceRanges(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IDistanceRange).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ICheckPlayerRelativeDistance> CreateICheckPlayerRelativeDistance(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int TargetEntityId = 0, VectorOffset ValidDistanceRangesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddValidDistanceRanges(builder, ValidDistanceRangesOffset);
		AddTargetEntityId(builder, TargetEntityId);
		AddType(builder, Type);
		return EndICheckPlayerRelativeDistance(builder);
	}

	public static void StartICheckPlayerRelativeDistance(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetEntityId(FlatBufferBuilder builder, int targetEntityId)
	{
		builder.AddInt(1, targetEntityId, 0);
	}

	public static void AddValidDistanceRanges(FlatBufferBuilder builder, VectorOffset validDistanceRangesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, validDistanceRangesOffset.Value, 0);
	}

	public static VectorOffset CreateValidDistanceRangesVector(FlatBufferBuilder builder, Offset<IDistanceRange>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateValidDistanceRangesVectorBlock(FlatBufferBuilder builder, Offset<IDistanceRange>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDistanceRange>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateValidDistanceRangesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDistanceRange>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDistanceRange>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateValidDistanceRangesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDistanceRange>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartValidDistanceRangesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICheckPlayerRelativeDistance> EndICheckPlayerRelativeDistance(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerRelativeDistance>(builder.EndTable());
	}

	public ICheckPlayerRelativeDistanceT UnPack()
	{
		ICheckPlayerRelativeDistanceT checkPlayerRelativeDistanceT = new ICheckPlayerRelativeDistanceT();
		UnPackTo(checkPlayerRelativeDistanceT);
		return checkPlayerRelativeDistanceT;
	}

	public void UnPackTo(ICheckPlayerRelativeDistanceT _o)
	{
		_o.Type = Type;
		_o.TargetEntityId = TargetEntityId;
		_o.ValidDistanceRanges = new List<IDistanceRangeT>();
		for (int i = 0; i < ValidDistanceRangesLength; i++)
		{
			_o.ValidDistanceRanges.Add(ValidDistanceRanges(i).HasValue ? ValidDistanceRanges(i).Value.UnPack() : null);
		}
	}

	public static Offset<ICheckPlayerRelativeDistance> Pack(FlatBufferBuilder builder, ICheckPlayerRelativeDistanceT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset validDistanceRangesOffset = default;
		if (_o.ValidDistanceRanges != null)
		{
			Offset<IDistanceRange>[] array = new Offset<IDistanceRange>[_o.ValidDistanceRanges.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDistanceRange.Pack(builder, _o.ValidDistanceRanges[i]);
			}
			validDistanceRangesOffset = CreateValidDistanceRangesVector(builder, array);
		}
		return CreateICheckPlayerRelativeDistance(builder, _o.Type, _o.TargetEntityId, validDistanceRangesOffset);
	}
}
