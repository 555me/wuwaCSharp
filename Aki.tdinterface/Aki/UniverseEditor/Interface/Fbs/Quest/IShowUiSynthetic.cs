using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IShowUiSynthetic : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowUiType.All;
			}
			return (EShowUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityIdsLength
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

	public int ProductIdsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IShowUiSynthetic GetRootAsIShowUiSynthetic(ByteBuffer _bb)
	{
		return GetRootAsIShowUiSynthetic(_bb, default);
	}

	public static IShowUiSynthetic GetRootAsIShowUiSynthetic(ByteBuffer _bb, IShowUiSynthetic obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowUiSynthetic __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetEntityIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public int ProductIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetProductIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetProductIdsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<IShowUiSynthetic> CreateIShowUiSynthetic(FlatBufferBuilder builder, EShowUiType Type = EShowUiType.All, VectorOffset EntityIdsOffset = default(VectorOffset), VectorOffset ProductIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddProductIds(builder, ProductIdsOffset);
		AddEntityIds(builder, EntityIdsOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIShowUiSynthetic(builder);
	}

	public static void StartIShowUiSynthetic(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EShowUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityIds(FlatBufferBuilder builder, VectorOffset entityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, entityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddProductIds(FlatBufferBuilder builder, VectorOffset productIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, productIdsOffset.Value, 0);
	}

	public static VectorOffset CreateProductIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateProductIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateProductIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateProductIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartProductIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IShowUiSynthetic> EndIShowUiSynthetic(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowUiSynthetic>(builder.EndTable());
	}

	public IShowUiSyntheticT UnPack()
	{
		IShowUiSyntheticT showUiSyntheticT = new IShowUiSyntheticT();
		UnPackTo(showUiSyntheticT);
		return showUiSyntheticT;
	}

	public void UnPackTo(IShowUiSyntheticT _o)
	{
		_o.Type = Type;
		_o.EntityIds = new List<int>();
		for (int i = 0; i < EntityIdsLength; i++)
		{
			_o.EntityIds.Add(EntityIds(i));
		}
		_o.ProductIds = new List<int>();
		for (int j = 0; j < ProductIdsLength; j++)
		{
			_o.ProductIds.Add(ProductIds(j));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IShowUiSynthetic> Pack(FlatBufferBuilder builder, IShowUiSyntheticT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset entityIdsOffset = default;
		if (_o.EntityIds != null)
		{
			int[] data = _o.EntityIds.ToArray();
			entityIdsOffset = CreateEntityIdsVector(builder, data);
		}
		VectorOffset productIdsOffset = default;
		if (_o.ProductIds != null)
		{
			int[] data2 = _o.ProductIds.ToArray();
			productIdsOffset = CreateProductIdsVector(builder, data2);
		}
		return CreateIShowUiSynthetic(builder, _o.Type, entityIdsOffset, productIdsOffset, _o.NullMask);
	}
}
