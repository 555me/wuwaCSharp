using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IBrushGridLayer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Name
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int CellsLength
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

	public static IBrushGridLayer GetRootAsIBrushGridLayer(ByteBuffer _bb)
	{
		return GetRootAsIBrushGridLayer(_bb, default);
	}

	public static IBrushGridLayer GetRootAsIBrushGridLayer(ByteBuffer _bb, IBrushGridLayer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBrushGridLayer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public IVector2? Cells(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IVector2).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IBrushGridLayer> CreateIBrushGridLayer(FlatBufferBuilder builder, StringOffset NameOffset = default(StringOffset), VectorOffset CellsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCells(builder, CellsOffset);
		AddName(builder, NameOffset);
		return EndIBrushGridLayer(builder);
	}

	public static void StartIBrushGridLayer(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, nameOffset.Value, 0);
	}

	public static void AddCells(FlatBufferBuilder builder, VectorOffset cellsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, cellsOffset.Value, 0);
	}

	public static VectorOffset CreateCellsVector(FlatBufferBuilder builder, Offset<IVector2>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCellsVectorBlock(FlatBufferBuilder builder, Offset<IVector2>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IVector2>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCellsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IVector2>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IVector2>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCellsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IVector2>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCellsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IBrushGridLayer> EndIBrushGridLayer(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBrushGridLayer>(builder.EndTable());
	}

	public IBrushGridLayerT UnPack()
	{
		IBrushGridLayerT brushGridLayerT = new IBrushGridLayerT();
		UnPackTo(brushGridLayerT);
		return brushGridLayerT;
	}

	public void UnPackTo(IBrushGridLayerT _o)
	{
		_o.Name = Name;
		_o.Cells = new List<IVector2T>();
		for (int i = 0; i < CellsLength; i++)
		{
			_o.Cells.Add(Cells(i).HasValue ? Cells(i).Value.UnPack() : null);
		}
	}

	public static Offset<IBrushGridLayer> Pack(FlatBufferBuilder builder, IBrushGridLayerT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		VectorOffset cellsOffset = default;
		if (_o.Cells != null)
		{
			Offset<IVector2>[] array = new Offset<IVector2>[_o.Cells.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IVector2.Pack(builder, _o.Cells[i]);
			}
			cellsOffset = CreateCellsVector(builder, array);
		}
		return CreateIBrushGridLayer(builder, nameOffset, cellsOffset);
	}
}
