using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRecallEntityConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityGroupsLength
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

	public int RecallsLength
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

	public static IRecallEntityConfig GetRootAsIRecallEntityConfig(ByteBuffer _bb)
	{
		return GetRootAsIRecallEntityConfig(_bb, default);
	}

	public static IRecallEntityConfig GetRootAsIRecallEntityConfig(ByteBuffer _bb, IRecallEntityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRecallEntityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IRecallEntityGroup? EntityGroups(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IRecallEntityGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IRecallEntry? Recalls(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IRecallEntry).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IRecallEntityConfig> CreateIRecallEntityConfig(FlatBufferBuilder builder, VectorOffset EntityGroupsOffset = default(VectorOffset), VectorOffset RecallsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRecalls(builder, RecallsOffset);
		AddEntityGroups(builder, EntityGroupsOffset);
		return EndIRecallEntityConfig(builder);
	}

	public static void StartIRecallEntityConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityGroups(FlatBufferBuilder builder, VectorOffset entityGroupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entityGroupsOffset.Value, 0);
	}

	public static VectorOffset CreateEntityGroupsVector(FlatBufferBuilder builder, Offset<IRecallEntityGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityGroupsVectorBlock(FlatBufferBuilder builder, Offset<IRecallEntityGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IRecallEntityGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IRecallEntityGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IRecallEntityGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IRecallEntityGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRecalls(FlatBufferBuilder builder, VectorOffset recallsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, recallsOffset.Value, 0);
	}

	public static VectorOffset CreateRecallsVector(FlatBufferBuilder builder, Offset<IRecallEntry>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRecallsVectorBlock(FlatBufferBuilder builder, Offset<IRecallEntry>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IRecallEntry>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRecallsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IRecallEntry>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IRecallEntry>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRecallsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IRecallEntry>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRecallsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IRecallEntityConfig> EndIRecallEntityConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRecallEntityConfig>(builder.EndTable());
	}

	public IRecallEntityConfigT UnPack()
	{
		IRecallEntityConfigT recallEntityConfigT = new IRecallEntityConfigT();
		UnPackTo(recallEntityConfigT);
		return recallEntityConfigT;
	}

	public void UnPackTo(IRecallEntityConfigT _o)
	{
		_o.EntityGroups = new List<IRecallEntityGroupT>();
		for (int i = 0; i < EntityGroupsLength; i++)
		{
			_o.EntityGroups.Add(EntityGroups(i).HasValue ? EntityGroups(i).Value.UnPack() : null);
		}
		_o.Recalls = new List<IRecallEntryT>();
		for (int j = 0; j < RecallsLength; j++)
		{
			_o.Recalls.Add(Recalls(j).HasValue ? Recalls(j).Value.UnPack() : null);
		}
	}

	public static Offset<IRecallEntityConfig> Pack(FlatBufferBuilder builder, IRecallEntityConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset entityGroupsOffset = default;
		if (_o.EntityGroups != null)
		{
			Offset<IRecallEntityGroup>[] array = new Offset<IRecallEntityGroup>[_o.EntityGroups.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IRecallEntityGroup.Pack(builder, _o.EntityGroups[i]);
			}
			entityGroupsOffset = CreateEntityGroupsVector(builder, array);
		}
		VectorOffset recallsOffset = default;
		if (_o.Recalls != null)
		{
			Offset<IRecallEntry>[] array2 = new Offset<IRecallEntry>[_o.Recalls.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IRecallEntry.Pack(builder, _o.Recalls[j]);
			}
			recallsOffset = CreateRecallsVector(builder, array2);
		}
		return CreateIRecallEntityConfig(builder, entityGroupsOffset, recallsOffset);
	}
}
