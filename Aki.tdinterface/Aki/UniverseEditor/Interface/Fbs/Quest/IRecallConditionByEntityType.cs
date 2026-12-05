using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRecallConditionByEntityType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERecallConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERecallConditionType.ByEntityType;
			}
			return (ERecallConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ERecallOperation Operation
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ERecallOperation.Include;
			}
			return (ERecallOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityTypesLength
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

	public int AreaIdsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRecallConditionByEntityType GetRootAsIRecallConditionByEntityType(ByteBuffer _bb)
	{
		return GetRootAsIRecallConditionByEntityType(_bb, default);
	}

	public static IRecallConditionByEntityType GetRootAsIRecallConditionByEntityType(ByteBuffer _bb, IRecallConditionByEntityType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRecallConditionByEntityType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string EntityTypes(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int AreaIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAreaIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetAreaIdsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<IRecallConditionByEntityType> CreateIRecallConditionByEntityType(FlatBufferBuilder builder, ERecallConditionType Type = ERecallConditionType.ByEntityType, ERecallOperation Operation = ERecallOperation.Include, VectorOffset EntityTypesOffset = default(VectorOffset), VectorOffset AreaIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddAreaIds(builder, AreaIdsOffset);
		AddEntityTypes(builder, EntityTypesOffset);
		AddOperation(builder, Operation);
		AddType(builder, Type);
		return EndIRecallConditionByEntityType(builder);
	}

	public static void StartIRecallConditionByEntityType(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ERecallConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOperation(FlatBufferBuilder builder, ERecallOperation operation)
	{
		builder.AddByte(1, (byte)operation, (byte)0);
	}

	public static void AddEntityTypes(FlatBufferBuilder builder, VectorOffset entityTypesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, entityTypesOffset.Value, 0);
	}

	public static VectorOffset CreateEntityTypesVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityTypesVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityTypesVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityTypesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityTypesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAreaIds(FlatBufferBuilder builder, VectorOffset areaIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, areaIdsOffset.Value, 0);
	}

	public static VectorOffset CreateAreaIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAreaIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IRecallConditionByEntityType> EndIRecallConditionByEntityType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRecallConditionByEntityType>(builder.EndTable());
	}

	public IRecallConditionByEntityTypeT UnPack()
	{
		IRecallConditionByEntityTypeT recallConditionByEntityTypeT = new IRecallConditionByEntityTypeT();
		UnPackTo(recallConditionByEntityTypeT);
		return recallConditionByEntityTypeT;
	}

	public void UnPackTo(IRecallConditionByEntityTypeT _o)
	{
		_o.Type = Type;
		_o.Operation = Operation;
		_o.EntityTypes = new List<string>();
		for (int i = 0; i < EntityTypesLength; i++)
		{
			_o.EntityTypes.Add(EntityTypes(i));
		}
		_o.AreaIds = new List<int>();
		for (int j = 0; j < AreaIdsLength; j++)
		{
			_o.AreaIds.Add(AreaIds(j));
		}
	}

	public static Offset<IRecallConditionByEntityType> Pack(FlatBufferBuilder builder, IRecallConditionByEntityTypeT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset entityTypesOffset = default;
		if (_o.EntityTypes != null)
		{
			StringOffset[] array = new StringOffset[_o.EntityTypes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.EntityTypes[i]);
			}
			entityTypesOffset = CreateEntityTypesVector(builder, array);
		}
		VectorOffset areaIdsOffset = default;
		if (_o.AreaIds != null)
		{
			int[] data = _o.AreaIds.ToArray();
			areaIdsOffset = CreateAreaIdsVector(builder, data);
		}
		return CreateIRecallConditionByEntityType(builder, _o.Type, _o.Operation, entityTypesOffset, areaIdsOffset);
	}
}
