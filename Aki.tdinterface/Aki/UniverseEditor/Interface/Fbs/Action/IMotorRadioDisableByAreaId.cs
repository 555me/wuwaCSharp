using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorRadioDisableByAreaId : IFlatbufferObject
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

	public int AreaIdListLength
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

	public static IMotorRadioDisableByAreaId GetRootAsIMotorRadioDisableByAreaId(ByteBuffer _bb)
	{
		return GetRootAsIMotorRadioDisableByAreaId(_bb, default);
	}

	public static IMotorRadioDisableByAreaId GetRootAsIMotorRadioDisableByAreaId(ByteBuffer _bb, IMotorRadioDisableByAreaId obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorRadioDisableByAreaId __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int AreaIdList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAreaIdListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetAreaIdListArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IMotorRadioDisableByAreaId> CreateIMotorRadioDisableByAreaId(FlatBufferBuilder builder, EMotorRadioDisableRangeType Type = EMotorRadioDisableRangeType.ByAreaId, VectorOffset AreaIdListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAreaIdList(builder, AreaIdListOffset);
		AddType(builder, Type);
		return EndIMotorRadioDisableByAreaId(builder);
	}

	public static void StartIMotorRadioDisableByAreaId(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorRadioDisableRangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAreaIdList(FlatBufferBuilder builder, VectorOffset areaIdListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, areaIdListOffset.Value, 0);
	}

	public static VectorOffset CreateAreaIdListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAreaIdListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IMotorRadioDisableByAreaId> EndIMotorRadioDisableByAreaId(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorRadioDisableByAreaId>(builder.EndTable());
	}

	public IMotorRadioDisableByAreaIdT UnPack()
	{
		IMotorRadioDisableByAreaIdT motorRadioDisableByAreaIdT = new IMotorRadioDisableByAreaIdT();
		UnPackTo(motorRadioDisableByAreaIdT);
		return motorRadioDisableByAreaIdT;
	}

	public void UnPackTo(IMotorRadioDisableByAreaIdT _o)
	{
		_o.Type = Type;
		_o.AreaIdList = new List<int>();
		for (int i = 0; i < AreaIdListLength; i++)
		{
			_o.AreaIdList.Add(AreaIdList(i));
		}
	}

	public static Offset<IMotorRadioDisableByAreaId> Pack(FlatBufferBuilder builder, IMotorRadioDisableByAreaIdT _o)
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
		VectorOffset areaIdListOffset = default;
		if (_o.AreaIdList != null)
		{
			int[] data = _o.AreaIdList.ToArray();
			areaIdListOffset = CreateAreaIdListVector(builder, data);
		}
		return CreateIMotorRadioDisableByAreaId(builder, _o.Type, areaIdListOffset);
	}
}
