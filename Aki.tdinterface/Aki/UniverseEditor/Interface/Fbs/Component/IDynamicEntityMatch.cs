using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicEntityMatch : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IEntityCategory? Category
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityCategory).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EEntityCategory CategoryType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EEntityCategory.MonsterMatchType;
			}
			return (EEntityCategory)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityIdsLength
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

	public IEntityState? State
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int HasPropertyLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int NoPropertyLength
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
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

	public static IDynamicEntityMatch GetRootAsIDynamicEntityMatch(ByteBuffer _bb)
	{
		return GetRootAsIDynamicEntityMatch(_bb, default);
	}

	public static IDynamicEntityMatch GetRootAsIDynamicEntityMatch(ByteBuffer _bb, IDynamicEntityMatch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicEntityMatch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetEntityIdsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public EEntityPropertyType HasProperty(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return EEntityPropertyType.Lock;
		}
		return (EEntityPropertyType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EEntityPropertyType> GetHasPropertyBytes()
	{
		return __p.__vector_as_span<EEntityPropertyType>(12, 1);
	}

	public EEntityPropertyType[] GetHasPropertyArray()
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EEntityPropertyType[] array = new EEntityPropertyType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EEntityPropertyType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public EEntityPropertyType NoProperty(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return EEntityPropertyType.Lock;
		}
		return (EEntityPropertyType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EEntityPropertyType> GetNoPropertyBytes()
	{
		return __p.__vector_as_span<EEntityPropertyType>(14, 1);
	}

	public EEntityPropertyType[] GetNoPropertyArray()
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EEntityPropertyType[] array = new EEntityPropertyType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EEntityPropertyType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<IDynamicEntityMatch> CreateIDynamicEntityMatch(FlatBufferBuilder builder, Offset<IEntityCategory> CategoryOffset = default(Offset<IEntityCategory>), EEntityCategory CategoryType = EEntityCategory.MonsterMatchType, VectorOffset EntityIdsOffset = default(VectorOffset), Offset<IEntityState> StateOffset = default(Offset<IEntityState>), VectorOffset HasPropertyOffset = default(VectorOffset), VectorOffset NoPropertyOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddNoProperty(builder, NoPropertyOffset);
		AddHasProperty(builder, HasPropertyOffset);
		AddState(builder, StateOffset);
		AddEntityIds(builder, EntityIdsOffset);
		AddCategory(builder, CategoryOffset);
		AddNullMask(builder, NullMask);
		AddCategoryType(builder, CategoryType);
		return EndIDynamicEntityMatch(builder);
	}

	public static void StartIDynamicEntityMatch(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddCategory(FlatBufferBuilder builder, Offset<IEntityCategory> categoryOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, categoryOffset.Value, 0);
	}

	public static void AddCategoryType(FlatBufferBuilder builder, EEntityCategory categoryType)
	{
		builder.AddByte(1, (byte)categoryType, (byte)0);
	}

	public static void AddEntityIds(FlatBufferBuilder builder, VectorOffset entityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, entityIdsOffset.Value, 0);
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

	public static void AddState(FlatBufferBuilder builder, Offset<IEntityState> stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, stateOffset.Value, 0);
	}

	public static void AddHasProperty(FlatBufferBuilder builder, VectorOffset hasPropertyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, hasPropertyOffset.Value, 0);
	}

	public static VectorOffset CreateHasPropertyVector(FlatBufferBuilder builder, EEntityPropertyType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHasPropertyVectorBlock(FlatBufferBuilder builder, EEntityPropertyType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EEntityPropertyType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHasPropertyVectorBlock(FlatBufferBuilder builder, ArraySegment<EEntityPropertyType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EEntityPropertyType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHasPropertyVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EEntityPropertyType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHasPropertyVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddNoProperty(FlatBufferBuilder builder, VectorOffset noPropertyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, noPropertyOffset.Value, 0);
	}

	public static VectorOffset CreateNoPropertyVector(FlatBufferBuilder builder, EEntityPropertyType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNoPropertyVectorBlock(FlatBufferBuilder builder, EEntityPropertyType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EEntityPropertyType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNoPropertyVectorBlock(FlatBufferBuilder builder, ArraySegment<EEntityPropertyType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EEntityPropertyType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNoPropertyVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EEntityPropertyType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNoPropertyVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IDynamicEntityMatch> EndIDynamicEntityMatch(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicEntityMatch>(builder.EndTable());
	}

	public IDynamicEntityMatchT UnPack()
	{
		IDynamicEntityMatchT dynamicEntityMatchT = new IDynamicEntityMatchT();
		UnPackTo(dynamicEntityMatchT);
		return dynamicEntityMatchT;
	}

	public void UnPackTo(IDynamicEntityMatchT _o)
	{
		_o.Category = (Category.HasValue ? Category.Value.UnPack() : null);
		_o.CategoryType = CategoryType;
		_o.EntityIds = new List<int>();
		for (int i = 0; i < EntityIdsLength; i++)
		{
			_o.EntityIds.Add(EntityIds(i));
		}
		_o.State = (State.HasValue ? State.Value.UnPack() : null);
		_o.HasProperty = new List<EEntityPropertyType>();
		for (int j = 0; j < HasPropertyLength; j++)
		{
			_o.HasProperty.Add(HasProperty(j));
		}
		_o.NoProperty = new List<EEntityPropertyType>();
		for (int k = 0; k < NoPropertyLength; k++)
		{
			_o.NoProperty.Add(NoProperty(k));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IDynamicEntityMatch> Pack(FlatBufferBuilder builder, IDynamicEntityMatchT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEntityCategory> categoryOffset = ((_o.Category == null) ? default(Offset<IEntityCategory>) : IEntityCategory.Pack(builder, _o.Category));
		VectorOffset entityIdsOffset = default;
		if (_o.EntityIds != null)
		{
			int[] data = _o.EntityIds.ToArray();
			entityIdsOffset = CreateEntityIdsVector(builder, data);
		}
		Offset<IEntityState> stateOffset = ((_o.State == null) ? default(Offset<IEntityState>) : IEntityState.Pack(builder, _o.State));
		VectorOffset hasPropertyOffset = default;
		if (_o.HasProperty != null)
		{
			EEntityPropertyType[] data2 = _o.HasProperty.ToArray();
			hasPropertyOffset = CreateHasPropertyVector(builder, data2);
		}
		VectorOffset noPropertyOffset = default;
		if (_o.NoProperty != null)
		{
			EEntityPropertyType[] data3 = _o.NoProperty.ToArray();
			noPropertyOffset = CreateNoPropertyVector(builder, data3);
		}
		return CreateIDynamicEntityMatch(builder, categoryOffset, _o.CategoryType, entityIdsOffset, stateOffset, hasPropertyOffset, noPropertyOffset, _o.NullMask);
	}
}
