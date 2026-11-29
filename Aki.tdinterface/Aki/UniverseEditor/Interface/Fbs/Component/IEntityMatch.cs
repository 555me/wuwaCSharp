using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityMatch : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool AllCharacter
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool OnlyPlayer
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int CategoriesLength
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

	public int EntityIdsLength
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

	public int StatesLength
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

	public int PerformanceStatesLength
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

	public static IEntityMatch GetRootAsIEntityMatch(ByteBuffer _bb)
	{
		return GetRootAsIEntityMatch(_bb, default);
	}

	public static IEntityMatch GetRootAsIEntityMatch(ByteBuffer _bb, IEntityMatch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityMatch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityCategory? Categories(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityCategory).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetEntityIdsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public IEntityState? States(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityState).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string PerformanceStates(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IEntityMatch> CreateIEntityMatch(FlatBufferBuilder builder, bool AllCharacter = false, bool OnlyPlayer = false, VectorOffset CategoriesOffset = default(VectorOffset), VectorOffset EntityIdsOffset = default(VectorOffset), VectorOffset StatesOffset = default(VectorOffset), VectorOffset PerformanceStatesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddPerformanceStates(builder, PerformanceStatesOffset);
		AddStates(builder, StatesOffset);
		AddEntityIds(builder, EntityIdsOffset);
		AddCategories(builder, CategoriesOffset);
		AddNullMask(builder, NullMask);
		AddOnlyPlayer(builder, OnlyPlayer);
		AddAllCharacter(builder, AllCharacter);
		return EndIEntityMatch(builder);
	}

	public static void StartIEntityMatch(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddAllCharacter(FlatBufferBuilder builder, bool allCharacter)
	{
		builder.AddBool(0, allCharacter, false);
	}

	public static void AddOnlyPlayer(FlatBufferBuilder builder, bool onlyPlayer)
	{
		builder.AddBool(1, onlyPlayer, false);
	}

	public static void AddCategories(FlatBufferBuilder builder, VectorOffset categoriesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, categoriesOffset.Value, 0);
	}

	public static VectorOffset CreateCategoriesVector(FlatBufferBuilder builder, Offset<IEntityCategory>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCategoriesVectorBlock(FlatBufferBuilder builder, Offset<IEntityCategory>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityCategory>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCategoriesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityCategory>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityCategory>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCategoriesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityCategory>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCategoriesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEntityIds(FlatBufferBuilder builder, VectorOffset entityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, entityIdsOffset.Value, 0);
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

	public static void AddStates(FlatBufferBuilder builder, VectorOffset statesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, statesOffset.Value, 0);
	}

	public static VectorOffset CreateStatesVector(FlatBufferBuilder builder, Offset<IEntityState>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStatesVectorBlock(FlatBufferBuilder builder, Offset<IEntityState>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStatesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityState>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStatesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityState>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStatesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPerformanceStates(FlatBufferBuilder builder, VectorOffset performanceStatesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, performanceStatesOffset.Value, 0);
	}

	public static VectorOffset CreatePerformanceStatesVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceStatesVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceStatesVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceStatesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPerformanceStatesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IEntityMatch> EndIEntityMatch(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityMatch>(builder.EndTable());
	}

	public IEntityMatchT UnPack()
	{
		IEntityMatchT entityMatchT = new IEntityMatchT();
		UnPackTo(entityMatchT);
		return entityMatchT;
	}

	public void UnPackTo(IEntityMatchT _o)
	{
		_o.AllCharacter = AllCharacter;
		_o.OnlyPlayer = OnlyPlayer;
		_o.Categories = new List<IEntityCategoryT>();
		for (int i = 0; i < CategoriesLength; i++)
		{
			_o.Categories.Add(Categories(i).HasValue ? Categories(i).Value.UnPack() : null);
		}
		_o.EntityIds = new List<int>();
		for (int j = 0; j < EntityIdsLength; j++)
		{
			_o.EntityIds.Add(EntityIds(j));
		}
		_o.States = new List<IEntityStateT>();
		for (int k = 0; k < StatesLength; k++)
		{
			_o.States.Add(States(k).HasValue ? States(k).Value.UnPack() : null);
		}
		_o.PerformanceStates = new List<string>();
		for (int l = 0; l < PerformanceStatesLength; l++)
		{
			_o.PerformanceStates.Add(PerformanceStates(l));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityMatch> Pack(FlatBufferBuilder builder, IEntityMatchT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset categoriesOffset = default;
		if (_o.Categories != null)
		{
			Offset<IEntityCategory>[] array = new Offset<IEntityCategory>[_o.Categories.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityCategory.Pack(builder, _o.Categories[i]);
			}
			categoriesOffset = CreateCategoriesVector(builder, array);
		}
		VectorOffset entityIdsOffset = default;
		if (_o.EntityIds != null)
		{
			int[] data = _o.EntityIds.ToArray();
			entityIdsOffset = CreateEntityIdsVector(builder, data);
		}
		VectorOffset statesOffset = default;
		if (_o.States != null)
		{
			Offset<IEntityState>[] array2 = new Offset<IEntityState>[_o.States.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IEntityState.Pack(builder, _o.States[j]);
			}
			statesOffset = CreateStatesVector(builder, array2);
		}
		VectorOffset performanceStatesOffset = default;
		if (_o.PerformanceStates != null)
		{
			StringOffset[] array3 = new StringOffset[_o.PerformanceStates.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = builder.CreateString(_o.PerformanceStates[k]);
			}
			performanceStatesOffset = CreatePerformanceStatesVector(builder, array3);
		}
		return CreateIEntityMatch(builder, _o.AllCharacter, _o.OnlyPlayer, categoriesOffset, entityIdsOffset, statesOffset, performanceStatesOffset, _o.NullMask);
	}
}
