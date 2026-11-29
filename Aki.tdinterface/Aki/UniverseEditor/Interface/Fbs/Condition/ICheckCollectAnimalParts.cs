using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckCollectAnimalParts : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetAnimal
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ECheckEntityPerformanceAttributeType CheckType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECheckEntityPerformanceAttributeType.MatchAll;
			}
			return (ECheckEntityPerformanceAttributeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SlotsLength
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

	public static ICheckCollectAnimalParts GetRootAsICheckCollectAnimalParts(ByteBuffer _bb)
	{
		return GetRootAsICheckCollectAnimalParts(_bb, default);
	}

	public static ICheckCollectAnimalParts GetRootAsICheckCollectAnimalParts(ByteBuffer _bb, ICheckCollectAnimalParts obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckCollectAnimalParts __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ECollectAnimalPartSlot Slots(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return ECollectAnimalPartSlot.Slot0;
		}
		return (ECollectAnimalPartSlot)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<ECollectAnimalPartSlot> GetSlotsBytes()
	{
		return __p.__vector_as_span<ECollectAnimalPartSlot>(10, 1);
	}

	public ECollectAnimalPartSlot[] GetSlotsArray()
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		ECollectAnimalPartSlot[] array = new ECollectAnimalPartSlot[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (ECollectAnimalPartSlot)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<ICheckCollectAnimalParts> CreateICheckCollectAnimalParts(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int TargetAnimal = 0, ECheckEntityPerformanceAttributeType CheckType = ECheckEntityPerformanceAttributeType.MatchAll, VectorOffset SlotsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddSlots(builder, SlotsOffset);
		AddTargetAnimal(builder, TargetAnimal);
		AddNullMask(builder, NullMask);
		AddCheckType(builder, CheckType);
		AddType(builder, Type);
		return EndICheckCollectAnimalParts(builder);
	}

	public static void StartICheckCollectAnimalParts(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetAnimal(FlatBufferBuilder builder, int targetAnimal)
	{
		builder.AddInt(1, targetAnimal, 0);
	}

	public static void AddCheckType(FlatBufferBuilder builder, ECheckEntityPerformanceAttributeType checkType)
	{
		builder.AddByte(2, (byte)checkType, (byte)0);
	}

	public static void AddSlots(FlatBufferBuilder builder, VectorOffset slotsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, slotsOffset.Value, 0);
	}

	public static VectorOffset CreateSlotsVector(FlatBufferBuilder builder, ECollectAnimalPartSlot[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSlotsVectorBlock(FlatBufferBuilder builder, ECollectAnimalPartSlot[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<ECollectAnimalPartSlot>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSlotsVectorBlock(FlatBufferBuilder builder, ArraySegment<ECollectAnimalPartSlot> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<ECollectAnimalPartSlot>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSlotsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<ECollectAnimalPartSlot>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSlotsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ICheckCollectAnimalParts> EndICheckCollectAnimalParts(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckCollectAnimalParts>(builder.EndTable());
	}

	public ICheckCollectAnimalPartsT UnPack()
	{
		ICheckCollectAnimalPartsT checkCollectAnimalPartsT = new ICheckCollectAnimalPartsT();
		UnPackTo(checkCollectAnimalPartsT);
		return checkCollectAnimalPartsT;
	}

	public void UnPackTo(ICheckCollectAnimalPartsT _o)
	{
		_o.Type = Type;
		_o.TargetAnimal = TargetAnimal;
		_o.CheckType = CheckType;
		_o.Slots = new List<ECollectAnimalPartSlot>();
		for (int i = 0; i < SlotsLength; i++)
		{
			_o.Slots.Add(Slots(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ICheckCollectAnimalParts> Pack(FlatBufferBuilder builder, ICheckCollectAnimalPartsT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset slotsOffset = default;
		if (_o.Slots != null)
		{
			ECollectAnimalPartSlot[] data = _o.Slots.ToArray();
			slotsOffset = CreateSlotsVector(builder, data);
		}
		return CreateICheckCollectAnimalParts(builder, _o.Type, _o.TargetAnimal, _o.CheckType, slotsOffset, _o.NullMask);
	}
}
