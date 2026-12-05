using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct IFrequencyDetectGraphicsSegment : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PointsLength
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

	public static IFrequencyDetectGraphicsSegment GetRootAsIFrequencyDetectGraphicsSegment(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyDetectGraphicsSegment(_bb, default);
	}

	public static IFrequencyDetectGraphicsSegment GetRootAsIFrequencyDetectGraphicsSegment(ByteBuffer _bb, IFrequencyDetectGraphicsSegment obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyDetectGraphicsSegment __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string Points(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IFrequencyDetectGraphicsSegment> CreateIFrequencyDetectGraphicsSegment(FlatBufferBuilder builder, VectorOffset PointsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddPoints(builder, PointsOffset);
		return EndIFrequencyDetectGraphicsSegment(builder);
	}

	public static void StartIFrequencyDetectGraphicsSegment(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddPoints(FlatBufferBuilder builder, VectorOffset pointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, pointsOffset.Value, 0);
	}

	public static VectorOffset CreatePointsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IFrequencyDetectGraphicsSegment> EndIFrequencyDetectGraphicsSegment(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFrequencyDetectGraphicsSegment>(builder.EndTable());
	}

	public IFrequencyDetectGraphicsSegmentT UnPack()
	{
		IFrequencyDetectGraphicsSegmentT frequencyDetectGraphicsSegmentT = new IFrequencyDetectGraphicsSegmentT();
		UnPackTo(frequencyDetectGraphicsSegmentT);
		return frequencyDetectGraphicsSegmentT;
	}

	public void UnPackTo(IFrequencyDetectGraphicsSegmentT _o)
	{
		_o.Points = new List<string>();
		for (int i = 0; i < PointsLength; i++)
		{
			_o.Points.Add(Points(i));
		}
	}

	public static Offset<IFrequencyDetectGraphicsSegment> Pack(FlatBufferBuilder builder, IFrequencyDetectGraphicsSegmentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset pointsOffset = default;
		if (_o.Points != null)
		{
			StringOffset[] array = new StringOffset[_o.Points.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.Points[i]);
			}
			pointsOffset = CreatePointsVector(builder, array);
		}
		return CreateIFrequencyDetectGraphicsSegment(builder, pointsOffset);
	}
}
