using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInstrumentQteConfig_QteSequenceRow : IFlatbufferObject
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

	public static IInstrumentQteConfig_QteSequenceRow GetRootAsIInstrumentQteConfig_QteSequenceRow(ByteBuffer _bb)
	{
		return GetRootAsIInstrumentQteConfig_QteSequenceRow(_bb, default);
	}

	public static IInstrumentQteConfig_QteSequenceRow GetRootAsIInstrumentQteConfig_QteSequenceRow(ByteBuffer _bb, IInstrumentQteConfig_QteSequenceRow obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInstrumentQteConfig_QteSequenceRow __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Items(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemsBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetItemsArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public static Offset<IInstrumentQteConfig_QteSequenceRow> CreateIInstrumentQteConfig_QteSequenceRow(FlatBufferBuilder builder, VectorOffset ItemsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddItems(builder, ItemsOffset);
		return EndIInstrumentQteConfig_QteSequenceRow(builder);
	}

	public static void StartIInstrumentQteConfig_QteSequenceRow(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddItems(FlatBufferBuilder builder, VectorOffset itemsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, itemsOffset.Value, 0);
	}

	public static VectorOffset CreateItemsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartItemsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IInstrumentQteConfig_QteSequenceRow> EndIInstrumentQteConfig_QteSequenceRow(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInstrumentQteConfig_QteSequenceRow>(builder.EndTable());
	}

	public IInstrumentQteConfig_QteSequenceRowT UnPack()
	{
		IInstrumentQteConfig_QteSequenceRowT instrumentQteConfig_QteSequenceRowT = new IInstrumentQteConfig_QteSequenceRowT();
		UnPackTo(instrumentQteConfig_QteSequenceRowT);
		return instrumentQteConfig_QteSequenceRowT;
	}

	public void UnPackTo(IInstrumentQteConfig_QteSequenceRowT _o)
	{
		_o.Items = new List<int>();
		for (int i = 0; i < ItemsLength; i++)
		{
			_o.Items.Add(Items(i));
		}
	}

	public static Offset<IInstrumentQteConfig_QteSequenceRow> Pack(FlatBufferBuilder builder, IInstrumentQteConfig_QteSequenceRowT _o)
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
			int[] data = _o.Items.ToArray();
			itemsOffset = CreateItemsVector(builder, data);
		}
		return CreateIInstrumentQteConfig_QteSequenceRow(builder, itemsOffset);
	}
}
