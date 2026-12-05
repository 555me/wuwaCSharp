using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct IFrequencyDetectGraphicsConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IFrequencyDetectGraphicsConfig_Canvas? Canvas
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IFrequencyDetectGraphicsConfig_Canvas).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LinesLength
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

	public static IFrequencyDetectGraphicsConfig GetRootAsIFrequencyDetectGraphicsConfig(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyDetectGraphicsConfig(_bb, default);
	}

	public static IFrequencyDetectGraphicsConfig GetRootAsIFrequencyDetectGraphicsConfig(ByteBuffer _bb, IFrequencyDetectGraphicsConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyDetectGraphicsConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IFrequencyDetectGraphicsLine? Lines(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IFrequencyDetectGraphicsLine).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFrequencyDetectGraphicsConfig> CreateIFrequencyDetectGraphicsConfig(FlatBufferBuilder builder, Offset<IFrequencyDetectGraphicsConfig_Canvas> CanvasOffset = default(Offset<IFrequencyDetectGraphicsConfig_Canvas>), VectorOffset LinesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLines(builder, LinesOffset);
		AddCanvas(builder, CanvasOffset);
		return EndIFrequencyDetectGraphicsConfig(builder);
	}

	public static void StartIFrequencyDetectGraphicsConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCanvas(FlatBufferBuilder builder, Offset<IFrequencyDetectGraphicsConfig_Canvas> canvasOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, canvasOffset.Value, 0);
	}

	public static void AddLines(FlatBufferBuilder builder, VectorOffset linesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, linesOffset.Value, 0);
	}

	public static VectorOffset CreateLinesVector(FlatBufferBuilder builder, Offset<IFrequencyDetectGraphicsLine>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLinesVectorBlock(FlatBufferBuilder builder, Offset<IFrequencyDetectGraphicsLine>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFrequencyDetectGraphicsLine>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLinesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFrequencyDetectGraphicsLine>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFrequencyDetectGraphicsLine>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLinesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFrequencyDetectGraphicsLine>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLinesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IFrequencyDetectGraphicsConfig> EndIFrequencyDetectGraphicsConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFrequencyDetectGraphicsConfig>(builder.EndTable());
	}

	public IFrequencyDetectGraphicsConfigT UnPack()
	{
		IFrequencyDetectGraphicsConfigT frequencyDetectGraphicsConfigT = new IFrequencyDetectGraphicsConfigT();
		UnPackTo(frequencyDetectGraphicsConfigT);
		return frequencyDetectGraphicsConfigT;
	}

	public void UnPackTo(IFrequencyDetectGraphicsConfigT _o)
	{
		_o.Canvas = (Canvas.HasValue ? Canvas.Value.UnPack() : null);
		_o.Lines = new List<IFrequencyDetectGraphicsLineT>();
		for (int i = 0; i < LinesLength; i++)
		{
			_o.Lines.Add(Lines(i).HasValue ? Lines(i).Value.UnPack() : null);
		}
	}

	public static Offset<IFrequencyDetectGraphicsConfig> Pack(FlatBufferBuilder builder, IFrequencyDetectGraphicsConfigT _o)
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
		Offset<IFrequencyDetectGraphicsConfig_Canvas> canvasOffset = ((_o.Canvas == null) ? default(Offset<IFrequencyDetectGraphicsConfig_Canvas>) : IFrequencyDetectGraphicsConfig_Canvas.Pack(builder, _o.Canvas));
		VectorOffset linesOffset = default;
		if (_o.Lines != null)
		{
			Offset<IFrequencyDetectGraphicsLine>[] array = new Offset<IFrequencyDetectGraphicsLine>[_o.Lines.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IFrequencyDetectGraphicsLine.Pack(builder, _o.Lines[i]);
			}
			linesOffset = CreateLinesVector(builder, array);
		}
		return CreateIFrequencyDetectGraphicsConfig(builder, canvasOffset, linesOffset);
	}
}
