using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct ICombinationTriggerShape : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETriggerShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETriggerShape.Box;
			}
			return (ETriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CombinationShapesTypeLength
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

	public int CombinationShapesLength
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

	public static ICombinationTriggerShape GetRootAsICombinationTriggerShape(ByteBuffer _bb)
	{
		return GetRootAsICombinationTriggerShape(_bb, default);
	}

	public static ICombinationTriggerShape GetRootAsICombinationTriggerShape(ByteBuffer _bb, ICombinationTriggerShape obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICombinationTriggerShape __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TCombinationTriggerShape CombinationShapesType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return TCombinationTriggerShape.NONE;
		}
		return (TCombinationTriggerShape)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TCombinationTriggerShape> GetCombinationShapesTypeBytes()
	{
		return __p.__vector_as_span<TCombinationTriggerShape>(6, 1);
	}

	public TCombinationTriggerShape[] GetCombinationShapesTypeArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TCombinationTriggerShape[] array = new TCombinationTriggerShape[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TCombinationTriggerShape)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? CombinationShapes<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ICombinationTriggerShape> CreateICombinationTriggerShape(FlatBufferBuilder builder, ETriggerShape Type = ETriggerShape.Box, VectorOffset CombinationShapes_typeOffset = default(VectorOffset), VectorOffset CombinationShapesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCombinationShapes(builder, CombinationShapesOffset);
		AddCombinationShapesType(builder, CombinationShapes_typeOffset);
		AddType(builder, Type);
		return EndICombinationTriggerShape(builder);
	}

	public static void StartICombinationTriggerShape(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETriggerShape type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCombinationShapesType(FlatBufferBuilder builder, VectorOffset combinationShapesTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, combinationShapesTypeOffset.Value, 0);
	}

	public static VectorOffset CreateCombinationShapesTypeVector(FlatBufferBuilder builder, TCombinationTriggerShape[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCombinationShapesTypeVectorBlock(FlatBufferBuilder builder, TCombinationTriggerShape[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TCombinationTriggerShape>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCombinationShapesTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TCombinationTriggerShape> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TCombinationTriggerShape>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCombinationShapesTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TCombinationTriggerShape>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCombinationShapesTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddCombinationShapes(FlatBufferBuilder builder, VectorOffset combinationShapesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, combinationShapesOffset.Value, 0);
	}

	public static VectorOffset CreateCombinationShapesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCombinationShapesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCombinationShapesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCombinationShapesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCombinationShapesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICombinationTriggerShape> EndICombinationTriggerShape(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICombinationTriggerShape>(builder.EndTable());
	}

	public ICombinationTriggerShapeT UnPack()
	{
		ICombinationTriggerShapeT combinationTriggerShapeT = new ICombinationTriggerShapeT();
		UnPackTo(combinationTriggerShapeT);
		return combinationTriggerShapeT;
	}

	public void UnPackTo(ICombinationTriggerShapeT _o)
	{
		_o.Type = Type;
		_o.CombinationShapes = new List<TCombinationTriggerShapeUnion>();
		for (int i = 0; i < CombinationShapesLength; i++)
		{
			TCombinationTriggerShapeUnion tCombinationTriggerShapeUnion = new TCombinationTriggerShapeUnion();
			tCombinationTriggerShapeUnion.Type = CombinationShapesType(i);
			switch (CombinationShapesType(i))
			{
			case TCombinationTriggerShape.IBoxTriggerShape:
				tCombinationTriggerShapeUnion.Value = (this.CombinationShapes<IBoxTriggerShape>(i).HasValue ? this.CombinationShapes<IBoxTriggerShape>(i).Value.UnPack() : null);
				break;
			case TCombinationTriggerShape.ISphereTriggerShape:
				tCombinationTriggerShapeUnion.Value = (this.CombinationShapes<ISphereTriggerShape>(i).HasValue ? this.CombinationShapes<ISphereTriggerShape>(i).Value.UnPack() : null);
				break;
			case TCombinationTriggerShape.IHollowSphereTriggerShape:
				tCombinationTriggerShapeUnion.Value = (this.CombinationShapes<IHollowSphereTriggerShape>(i).HasValue ? this.CombinationShapes<IHollowSphereTriggerShape>(i).Value.UnPack() : null);
				break;
			case TCombinationTriggerShape.ICylinderTriggerShape:
				tCombinationTriggerShapeUnion.Value = (this.CombinationShapes<ICylinderTriggerShape>(i).HasValue ? this.CombinationShapes<ICylinderTriggerShape>(i).Value.UnPack() : null);
				break;
			case TCombinationTriggerShape.IHollowCylinderTriggerShape:
				tCombinationTriggerShapeUnion.Value = (this.CombinationShapes<IHollowCylinderTriggerShape>(i).HasValue ? this.CombinationShapes<IHollowCylinderTriggerShape>(i).Value.UnPack() : null);
				break;
			case TCombinationTriggerShape.IConeTriggerShape:
				tCombinationTriggerShapeUnion.Value = (this.CombinationShapes<IConeTriggerShape>(i).HasValue ? this.CombinationShapes<IConeTriggerShape>(i).Value.UnPack() : null);
				break;
			case TCombinationTriggerShape.IVolumeTriggerShape:
				tCombinationTriggerShapeUnion.Value = (this.CombinationShapes<IVolumeTriggerShape>(i).HasValue ? this.CombinationShapes<IVolumeTriggerShape>(i).Value.UnPack() : null);
				break;
			case TCombinationTriggerShape.IActorRefVolume:
				tCombinationTriggerShapeUnion.Value = (this.CombinationShapes<IActorRefVolume>(i).HasValue ? this.CombinationShapes<IActorRefVolume>(i).Value.UnPack() : null);
				break;
			case TCombinationTriggerShape.IActorCollisionTriggerShape:
				tCombinationTriggerShapeUnion.Value = (this.CombinationShapes<IActorCollisionTriggerShape>(i).HasValue ? this.CombinationShapes<IActorCollisionTriggerShape>(i).Value.UnPack() : null);
				break;
			case TCombinationTriggerShape.ICombinationTriggerShape:
				tCombinationTriggerShapeUnion.Value = (this.CombinationShapes<ICombinationTriggerShape>(i).HasValue ? this.CombinationShapes<ICombinationTriggerShape>(i).Value.UnPack() : null);
				break;
			case TCombinationTriggerShape.ISpotlightTriggerShape:
				tCombinationTriggerShapeUnion.Value = (this.CombinationShapes<ISpotlightTriggerShape>(i).HasValue ? this.CombinationShapes<ISpotlightTriggerShape>(i).Value.UnPack() : null);
				break;
			}
			_o.CombinationShapes.Add(tCombinationTriggerShapeUnion);
		}
	}

	public static Offset<ICombinationTriggerShape> Pack(FlatBufferBuilder builder, ICombinationTriggerShapeT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset combinationShapes_typeOffset = default;
		if (_o.CombinationShapes != null)
		{
			TCombinationTriggerShape[] array = new TCombinationTriggerShape[_o.CombinationShapes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.CombinationShapes[i].Type;
			}
			combinationShapes_typeOffset = CreateCombinationShapesTypeVector(builder, array);
		}
		VectorOffset combinationShapesOffset = default;
		if (_o.CombinationShapes != null)
		{
			int[] array2 = new int[_o.CombinationShapes.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TCombinationTriggerShapeUnion.Pack(builder, _o.CombinationShapes[j]);
			}
			combinationShapesOffset = CreateCombinationShapesVector(builder, array2);
		}
		return CreateICombinationTriggerShape(builder, _o.Type, combinationShapes_typeOffset, combinationShapesOffset);
	}
}
