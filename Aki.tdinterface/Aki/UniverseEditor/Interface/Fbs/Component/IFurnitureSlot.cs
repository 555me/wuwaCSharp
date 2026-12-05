using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFurnitureSlot : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IFurnitureCamera? SlotCamera
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IFurnitureCamera).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISlotShape? SlotShape
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISlotShape).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FurnitureTag
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ExcludedFurnitureIdsLength
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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

	public static IFurnitureSlot GetRootAsIFurnitureSlot(ByteBuffer _bb)
	{
		return GetRootAsIFurnitureSlot(_bb, default);
	}

	public static IFurnitureSlot GetRootAsIFurnitureSlot(ByteBuffer _bb, IFurnitureSlot obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFurnitureSlot __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ExcludedFurnitureIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExcludedFurnitureIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetExcludedFurnitureIdsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<IFurnitureSlot> CreateIFurnitureSlot(FlatBufferBuilder builder, Offset<IFurnitureCamera> SlotCameraOffset = default(Offset<IFurnitureCamera>), Offset<ISlotShape> SlotShapeOffset = default(Offset<ISlotShape>), int FurnitureTag = 0, VectorOffset ExcludedFurnitureIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddExcludedFurnitureIds(builder, ExcludedFurnitureIdsOffset);
		AddFurnitureTag(builder, FurnitureTag);
		AddSlotShape(builder, SlotShapeOffset);
		AddSlotCamera(builder, SlotCameraOffset);
		AddNullMask(builder, NullMask);
		return EndIFurnitureSlot(builder);
	}

	public static void StartIFurnitureSlot(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddSlotCamera(FlatBufferBuilder builder, Offset<IFurnitureCamera> slotCameraOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, slotCameraOffset.Value, 0);
	}

	public static void AddSlotShape(FlatBufferBuilder builder, Offset<ISlotShape> slotShapeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, slotShapeOffset.Value, 0);
	}

	public static void AddFurnitureTag(FlatBufferBuilder builder, int furnitureTag)
	{
		builder.AddInt(2, furnitureTag, 0);
	}

	public static void AddExcludedFurnitureIds(FlatBufferBuilder builder, VectorOffset excludedFurnitureIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, excludedFurnitureIdsOffset.Value, 0);
	}

	public static VectorOffset CreateExcludedFurnitureIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludedFurnitureIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludedFurnitureIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludedFurnitureIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExcludedFurnitureIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IFurnitureSlot> EndIFurnitureSlot(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFurnitureSlot>(builder.EndTable());
	}

	public IFurnitureSlotT UnPack()
	{
		IFurnitureSlotT furnitureSlotT = new IFurnitureSlotT();
		UnPackTo(furnitureSlotT);
		return furnitureSlotT;
	}

	public void UnPackTo(IFurnitureSlotT _o)
	{
		_o.SlotCamera = (SlotCamera.HasValue ? SlotCamera.Value.UnPack() : null);
		_o.SlotShape = (SlotShape.HasValue ? SlotShape.Value.UnPack() : null);
		_o.FurnitureTag = FurnitureTag;
		_o.ExcludedFurnitureIds = new List<int>();
		for (int i = 0; i < ExcludedFurnitureIdsLength; i++)
		{
			_o.ExcludedFurnitureIds.Add(ExcludedFurnitureIds(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IFurnitureSlot> Pack(FlatBufferBuilder builder, IFurnitureSlotT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFurnitureCamera> slotCameraOffset = ((_o.SlotCamera == null) ? default(Offset<IFurnitureCamera>) : IFurnitureCamera.Pack(builder, _o.SlotCamera));
		Offset<ISlotShape> slotShapeOffset = ((_o.SlotShape == null) ? default(Offset<ISlotShape>) : ISlotShape.Pack(builder, _o.SlotShape));
		VectorOffset excludedFurnitureIdsOffset = default;
		if (_o.ExcludedFurnitureIds != null)
		{
			int[] data = _o.ExcludedFurnitureIds.ToArray();
			excludedFurnitureIdsOffset = CreateExcludedFurnitureIdsVector(builder, data);
		}
		return CreateIFurnitureSlot(builder, slotCameraOffset, slotShapeOffset, _o.FurnitureTag, excludedFurnitureIdsOffset, _o.NullMask);
	}
}
