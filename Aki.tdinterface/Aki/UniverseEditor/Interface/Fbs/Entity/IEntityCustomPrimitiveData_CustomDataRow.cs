using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityCustomPrimitiveData_CustomDataRow : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ItemsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityCustomPrimitiveData_CustomDataRow GetRootAsIEntityCustomPrimitiveData_CustomDataRow(ByteBuffer _bb)
	{
		return GetRootAsIEntityCustomPrimitiveData_CustomDataRow(_bb, default);
	}

	public static IEntityCustomPrimitiveData_CustomDataRow GetRootAsIEntityCustomPrimitiveData_CustomDataRow(ByteBuffer _bb, IEntityCustomPrimitiveData_CustomDataRow obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityCustomPrimitiveData_CustomDataRow __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float Items(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetItemsBytes()
	{
		return __p.__vector_as_span<float>(4, 4);
	}

	public float[] GetItemsArray()
	{
		return __p.__vector_as_array<float>(4);
	}

	public static Offset<IEntityCustomPrimitiveData_CustomDataRow> CreateIEntityCustomPrimitiveData_CustomDataRow(FlatBufferBuilder builder, VectorOffset ItemsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddItems(builder, ItemsOffset);
		return EndIEntityCustomPrimitiveData_CustomDataRow(builder);
	}

	public static void StartIEntityCustomPrimitiveData_CustomDataRow(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddItems(FlatBufferBuilder builder, VectorOffset itemsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, itemsOffset.Value, 0);
	}

	public static VectorOffset CreateItemsVector(FlatBufferBuilder builder, float[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddFloat(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, float[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<float>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, ArraySegment<float> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<float>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<float>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartItemsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEntityCustomPrimitiveData_CustomDataRow> EndIEntityCustomPrimitiveData_CustomDataRow(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityCustomPrimitiveData_CustomDataRow>(builder.EndTable());
	}

	public IEntityCustomPrimitiveData_CustomDataRowT UnPack()
	{
		IEntityCustomPrimitiveData_CustomDataRowT entityCustomPrimitiveData_CustomDataRowT = new IEntityCustomPrimitiveData_CustomDataRowT();
		UnPackTo(entityCustomPrimitiveData_CustomDataRowT);
		return entityCustomPrimitiveData_CustomDataRowT;
	}

	public void UnPackTo(IEntityCustomPrimitiveData_CustomDataRowT _o)
	{
		_o.Items = new List<float>();
		for (int i = 0; i < ItemsLength; i++)
		{
			_o.Items.Add(Items(i));
		}
	}

	public static Offset<IEntityCustomPrimitiveData_CustomDataRow> Pack(FlatBufferBuilder builder, IEntityCustomPrimitiveData_CustomDataRowT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset itemsOffset = default;
		if (_o.Items != null)
		{
			float[] data = _o.Items.ToArray();
			itemsOffset = CreateItemsVector(builder, data);
		}
		return CreateIEntityCustomPrimitiveData_CustomDataRow(builder, itemsOffset);
	}
}
