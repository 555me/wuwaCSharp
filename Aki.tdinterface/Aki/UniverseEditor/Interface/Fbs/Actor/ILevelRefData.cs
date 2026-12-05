using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Actor;

public struct ILevelRefData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string LevelPath
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int StreamingGroupsLength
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

	public static ILevelRefData GetRootAsILevelRefData(ByteBuffer _bb)
	{
		return GetRootAsILevelRefData(_bb, default);
	}

	public static ILevelRefData GetRootAsILevelRefData(ByteBuffer _bb, ILevelRefData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelRefData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLevelPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetLevelPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public IStreamingGroup? StreamingGroups(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IStreamingGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelRefData> CreateILevelRefData(FlatBufferBuilder builder, StringOffset LevelPathOffset = default(StringOffset), VectorOffset StreamingGroupsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddStreamingGroups(builder, StreamingGroupsOffset);
		AddLevelPath(builder, LevelPathOffset);
		return EndILevelRefData(builder);
	}

	public static void StartILevelRefData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLevelPath(FlatBufferBuilder builder, StringOffset levelPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, levelPathOffset.Value, 0);
	}

	public static void AddStreamingGroups(FlatBufferBuilder builder, VectorOffset streamingGroupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, streamingGroupsOffset.Value, 0);
	}

	public static VectorOffset CreateStreamingGroupsVector(FlatBufferBuilder builder, Offset<IStreamingGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStreamingGroupsVectorBlock(FlatBufferBuilder builder, Offset<IStreamingGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IStreamingGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStreamingGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IStreamingGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IStreamingGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStreamingGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IStreamingGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStreamingGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILevelRefData> EndILevelRefData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelRefData>(builder.EndTable());
	}

	public ILevelRefDataT UnPack()
	{
		ILevelRefDataT levelRefDataT = new ILevelRefDataT();
		UnPackTo(levelRefDataT);
		return levelRefDataT;
	}

	public void UnPackTo(ILevelRefDataT _o)
	{
		_o.LevelPath = LevelPath;
		_o.StreamingGroups = new List<IStreamingGroupT>();
		for (int i = 0; i < StreamingGroupsLength; i++)
		{
			_o.StreamingGroups.Add(StreamingGroups(i).HasValue ? StreamingGroups(i).Value.UnPack() : null);
		}
	}

	public static Offset<ILevelRefData> Pack(FlatBufferBuilder builder, ILevelRefDataT _o)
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
		StringOffset levelPathOffset = ((_o.LevelPath == null) ? default(StringOffset) : builder.CreateString(_o.LevelPath));
		VectorOffset streamingGroupsOffset = default;
		if (_o.StreamingGroups != null)
		{
			Offset<IStreamingGroup>[] array = new Offset<IStreamingGroup>[_o.StreamingGroups.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IStreamingGroup.Pack(builder, _o.StreamingGroups[i]);
			}
			streamingGroupsOffset = CreateStreamingGroupsVector(builder, array);
		}
		return CreateILevelRefData(builder, levelPathOffset, streamingGroupsOffset);
	}
}
