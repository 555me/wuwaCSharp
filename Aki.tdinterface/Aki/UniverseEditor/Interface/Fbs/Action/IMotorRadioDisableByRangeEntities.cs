using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorRadioDisableByRangeEntities : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorRadioDisableRangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorRadioDisableRangeType.ByAreaId;
			}
			return (EMotorRadioDisableRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RangeEntitiesLength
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

	public static IMotorRadioDisableByRangeEntities GetRootAsIMotorRadioDisableByRangeEntities(ByteBuffer _bb)
	{
		return GetRootAsIMotorRadioDisableByRangeEntities(_bb, default);
	}

	public static IMotorRadioDisableByRangeEntities GetRootAsIMotorRadioDisableByRangeEntities(ByteBuffer _bb, IMotorRadioDisableByRangeEntities obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorRadioDisableByRangeEntities __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RangeEntities(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRangeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetRangeEntitiesArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IMotorRadioDisableByRangeEntities> CreateIMotorRadioDisableByRangeEntities(FlatBufferBuilder builder, EMotorRadioDisableRangeType Type = EMotorRadioDisableRangeType.ByAreaId, VectorOffset RangeEntitiesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRangeEntities(builder, RangeEntitiesOffset);
		AddType(builder, Type);
		return EndIMotorRadioDisableByRangeEntities(builder);
	}

	public static void StartIMotorRadioDisableByRangeEntities(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorRadioDisableRangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRangeEntities(FlatBufferBuilder builder, VectorOffset rangeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rangeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateRangeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRangeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IMotorRadioDisableByRangeEntities> EndIMotorRadioDisableByRangeEntities(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorRadioDisableByRangeEntities>(builder.EndTable());
	}

	public IMotorRadioDisableByRangeEntitiesT UnPack()
	{
		IMotorRadioDisableByRangeEntitiesT motorRadioDisableByRangeEntitiesT = new IMotorRadioDisableByRangeEntitiesT();
		UnPackTo(motorRadioDisableByRangeEntitiesT);
		return motorRadioDisableByRangeEntitiesT;
	}

	public void UnPackTo(IMotorRadioDisableByRangeEntitiesT _o)
	{
		_o.Type = Type;
		_o.RangeEntities = new List<int>();
		for (int i = 0; i < RangeEntitiesLength; i++)
		{
			_o.RangeEntities.Add(RangeEntities(i));
		}
	}

	public static Offset<IMotorRadioDisableByRangeEntities> Pack(FlatBufferBuilder builder, IMotorRadioDisableByRangeEntitiesT _o)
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
		VectorOffset rangeEntitiesOffset = default;
		if (_o.RangeEntities != null)
		{
			int[] data = _o.RangeEntities.ToArray();
			rangeEntitiesOffset = CreateRangeEntitiesVector(builder, data);
		}
		return CreateIMotorRadioDisableByRangeEntities(builder, _o.Type, rangeEntitiesOffset);
	}
}
