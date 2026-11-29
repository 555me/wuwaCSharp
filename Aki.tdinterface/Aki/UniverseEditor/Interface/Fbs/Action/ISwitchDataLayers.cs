using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwitchDataLayers : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LoadDataLayersLength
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

	public int UnloadDataLayersLength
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

	public ISwitchDataLayersTransitionWithSequence? TransitionOption
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISwitchDataLayersTransitionWithSequence).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string MaterialDataForLoadedLayers
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MaterialDataForUnloadLayers
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISwitchDataLayers GetRootAsISwitchDataLayers(ByteBuffer _bb)
	{
		return GetRootAsISwitchDataLayers(_bb, default);
	}

	public static ISwitchDataLayers GetRootAsISwitchDataLayers(ByteBuffer _bb, ISwitchDataLayers obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwitchDataLayers __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int LoadDataLayers(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLoadDataLayersBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetLoadDataLayersArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public int UnloadDataLayers(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUnloadDataLayersBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetUnloadDataLayersArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public Span<byte> GetMaterialDataForLoadedLayersBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetMaterialDataForLoadedLayersArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetMaterialDataForUnloadLayersBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetMaterialDataForUnloadLayersArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<ISwitchDataLayers> CreateISwitchDataLayers(FlatBufferBuilder builder, VectorOffset LoadDataLayersOffset = default(VectorOffset), VectorOffset UnloadDataLayersOffset = default(VectorOffset), Offset<ISwitchDataLayersTransitionWithSequence> TransitionOptionOffset = default(Offset<ISwitchDataLayersTransitionWithSequence>), StringOffset MaterialDataForLoadedLayersOffset = default(StringOffset), StringOffset MaterialDataForUnloadLayersOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMaterialDataForUnloadLayers(builder, MaterialDataForUnloadLayersOffset);
		AddMaterialDataForLoadedLayers(builder, MaterialDataForLoadedLayersOffset);
		AddTransitionOption(builder, TransitionOptionOffset);
		AddUnloadDataLayers(builder, UnloadDataLayersOffset);
		AddLoadDataLayers(builder, LoadDataLayersOffset);
		return EndISwitchDataLayers(builder);
	}

	public static void StartISwitchDataLayers(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddLoadDataLayers(FlatBufferBuilder builder, VectorOffset loadDataLayersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, loadDataLayersOffset.Value, 0);
	}

	public static VectorOffset CreateLoadDataLayersVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLoadDataLayersVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLoadDataLayersVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLoadDataLayersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLoadDataLayersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddUnloadDataLayers(FlatBufferBuilder builder, VectorOffset unloadDataLayersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, unloadDataLayersOffset.Value, 0);
	}

	public static VectorOffset CreateUnloadDataLayersVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateUnloadDataLayersVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateUnloadDataLayersVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateUnloadDataLayersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartUnloadDataLayersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTransitionOption(FlatBufferBuilder builder, Offset<ISwitchDataLayersTransitionWithSequence> transitionOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, transitionOptionOffset.Value, 0);
	}

	public static void AddMaterialDataForLoadedLayers(FlatBufferBuilder builder, StringOffset materialDataForLoadedLayersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, materialDataForLoadedLayersOffset.Value, 0);
	}

	public static void AddMaterialDataForUnloadLayers(FlatBufferBuilder builder, StringOffset materialDataForUnloadLayersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, materialDataForUnloadLayersOffset.Value, 0);
	}

	public static Offset<ISwitchDataLayers> EndISwitchDataLayers(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISwitchDataLayers>(builder.EndTable());
	}

	public ISwitchDataLayersT UnPack()
	{
		ISwitchDataLayersT switchDataLayersT = new ISwitchDataLayersT();
		UnPackTo(switchDataLayersT);
		return switchDataLayersT;
	}

	public void UnPackTo(ISwitchDataLayersT _o)
	{
		_o.LoadDataLayers = new List<int>();
		for (int i = 0; i < LoadDataLayersLength; i++)
		{
			_o.LoadDataLayers.Add(LoadDataLayers(i));
		}
		_o.UnloadDataLayers = new List<int>();
		for (int j = 0; j < UnloadDataLayersLength; j++)
		{
			_o.UnloadDataLayers.Add(UnloadDataLayers(j));
		}
		_o.TransitionOption = (TransitionOption.HasValue ? TransitionOption.Value.UnPack() : null);
		_o.MaterialDataForLoadedLayers = MaterialDataForLoadedLayers;
		_o.MaterialDataForUnloadLayers = MaterialDataForUnloadLayers;
	}

	public static Offset<ISwitchDataLayers> Pack(FlatBufferBuilder builder, ISwitchDataLayersT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset loadDataLayersOffset = default;
		if (_o.LoadDataLayers != null)
		{
			int[] data = _o.LoadDataLayers.ToArray();
			loadDataLayersOffset = CreateLoadDataLayersVector(builder, data);
		}
		VectorOffset unloadDataLayersOffset = default;
		if (_o.UnloadDataLayers != null)
		{
			int[] data2 = _o.UnloadDataLayers.ToArray();
			unloadDataLayersOffset = CreateUnloadDataLayersVector(builder, data2);
		}
		Offset<ISwitchDataLayersTransitionWithSequence> transitionOptionOffset = ((_o.TransitionOption == null) ? default(Offset<ISwitchDataLayersTransitionWithSequence>) : ISwitchDataLayersTransitionWithSequence.Pack(builder, _o.TransitionOption));
		StringOffset materialDataForLoadedLayersOffset = ((_o.MaterialDataForLoadedLayers == null) ? default(StringOffset) : builder.CreateString(_o.MaterialDataForLoadedLayers));
		StringOffset materialDataForUnloadLayersOffset = ((_o.MaterialDataForUnloadLayers == null) ? default(StringOffset) : builder.CreateString(_o.MaterialDataForUnloadLayers));
		return CreateISwitchDataLayers(builder, loadDataLayersOffset, unloadDataLayersOffset, transitionOptionOffset, materialDataForLoadedLayersOffset, materialDataForUnloadLayersOffset);
	}
}
