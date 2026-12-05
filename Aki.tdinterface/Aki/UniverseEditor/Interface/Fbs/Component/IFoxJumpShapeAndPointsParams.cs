using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFoxJumpShapeAndPointsParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IBoxTriggerShape? BoxShape
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IBoxTriggerShape).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int PointOffsetsLength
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

	public static IFoxJumpShapeAndPointsParams GetRootAsIFoxJumpShapeAndPointsParams(ByteBuffer _bb)
	{
		return GetRootAsIFoxJumpShapeAndPointsParams(_bb, default);
	}

	public static IFoxJumpShapeAndPointsParams GetRootAsIFoxJumpShapeAndPointsParams(ByteBuffer _bb, IFoxJumpShapeAndPointsParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFoxJumpShapeAndPointsParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IVectorInfo? PointOffsets(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IVectorInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFoxJumpShapeAndPointsParams> CreateIFoxJumpShapeAndPointsParams(FlatBufferBuilder builder, Offset<IBoxTriggerShape> BoxShapeOffset = default(Offset<IBoxTriggerShape>), VectorOffset PointOffsetsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPointOffsets(builder, PointOffsetsOffset);
		AddBoxShape(builder, BoxShapeOffset);
		return EndIFoxJumpShapeAndPointsParams(builder);
	}

	public static void StartIFoxJumpShapeAndPointsParams(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddBoxShape(FlatBufferBuilder builder, Offset<IBoxTriggerShape> boxShapeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, boxShapeOffset.Value, 0);
	}

	public static void AddPointOffsets(FlatBufferBuilder builder, VectorOffset pointOffsetsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pointOffsetsOffset.Value, 0);
	}

	public static VectorOffset CreatePointOffsetsVector(FlatBufferBuilder builder, Offset<IVectorInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointOffsetsVectorBlock(FlatBufferBuilder builder, Offset<IVectorInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IVectorInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointOffsetsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IVectorInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IVectorInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointOffsetsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IVectorInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointOffsetsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IFoxJumpShapeAndPointsParams> EndIFoxJumpShapeAndPointsParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFoxJumpShapeAndPointsParams>(builder.EndTable());
	}

	public IFoxJumpShapeAndPointsParamsT UnPack()
	{
		IFoxJumpShapeAndPointsParamsT foxJumpShapeAndPointsParamsT = new IFoxJumpShapeAndPointsParamsT();
		UnPackTo(foxJumpShapeAndPointsParamsT);
		return foxJumpShapeAndPointsParamsT;
	}

	public void UnPackTo(IFoxJumpShapeAndPointsParamsT _o)
	{
		_o.BoxShape = (BoxShape.HasValue ? BoxShape.Value.UnPack() : null);
		_o.PointOffsets = new List<IVectorInfoT>();
		for (int i = 0; i < PointOffsetsLength; i++)
		{
			_o.PointOffsets.Add(PointOffsets(i).HasValue ? PointOffsets(i).Value.UnPack() : null);
		}
	}

	public static Offset<IFoxJumpShapeAndPointsParams> Pack(FlatBufferBuilder builder, IFoxJumpShapeAndPointsParamsT _o)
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
		Offset<IBoxTriggerShape> boxShapeOffset = ((_o.BoxShape == null) ? default(Offset<IBoxTriggerShape>) : IBoxTriggerShape.Pack(builder, _o.BoxShape));
		VectorOffset pointOffsetsOffset = default;
		if (_o.PointOffsets != null)
		{
			Offset<IVectorInfo>[] array = new Offset<IVectorInfo>[_o.PointOffsets.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IVectorInfo.Pack(builder, _o.PointOffsets[i]);
			}
			pointOffsetsOffset = CreatePointOffsetsVector(builder, array);
		}
		return CreateIFoxJumpShapeAndPointsParams(builder, boxShapeOffset, pointOffsetsOffset);
	}
}
