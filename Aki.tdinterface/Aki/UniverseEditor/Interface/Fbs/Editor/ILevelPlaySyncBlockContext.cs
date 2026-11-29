using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.SyncBlock;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ILevelPlaySyncBlockContext : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESyncBlockContext Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESyncBlockContext.Quest;
			}
			return (ESyncBlockContext)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SyncBlockGroupsLength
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

	public static ILevelPlaySyncBlockContext GetRootAsILevelPlaySyncBlockContext(ByteBuffer _bb)
	{
		return GetRootAsILevelPlaySyncBlockContext(_bb, default);
	}

	public static ILevelPlaySyncBlockContext GetRootAsILevelPlaySyncBlockContext(ByteBuffer _bb, ILevelPlaySyncBlockContext obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlaySyncBlockContext __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISyncBlockGroup? SyncBlockGroups(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISyncBlockGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelPlaySyncBlockContext> CreateILevelPlaySyncBlockContext(FlatBufferBuilder builder, ESyncBlockContext Type = ESyncBlockContext.Quest, VectorOffset SyncBlockGroupsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSyncBlockGroups(builder, SyncBlockGroupsOffset);
		AddType(builder, Type);
		return EndILevelPlaySyncBlockContext(builder);
	}

	public static void StartILevelPlaySyncBlockContext(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESyncBlockContext type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSyncBlockGroups(FlatBufferBuilder builder, VectorOffset syncBlockGroupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, syncBlockGroupsOffset.Value, 0);
	}

	public static VectorOffset CreateSyncBlockGroupsVector(FlatBufferBuilder builder, Offset<ISyncBlockGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSyncBlockGroupsVectorBlock(FlatBufferBuilder builder, Offset<ISyncBlockGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISyncBlockGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSyncBlockGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISyncBlockGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISyncBlockGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSyncBlockGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISyncBlockGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSyncBlockGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILevelPlaySyncBlockContext> EndILevelPlaySyncBlockContext(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlaySyncBlockContext>(builder.EndTable());
	}

	public ILevelPlaySyncBlockContextT UnPack()
	{
		ILevelPlaySyncBlockContextT levelPlaySyncBlockContextT = new ILevelPlaySyncBlockContextT();
		UnPackTo(levelPlaySyncBlockContextT);
		return levelPlaySyncBlockContextT;
	}

	public void UnPackTo(ILevelPlaySyncBlockContextT _o)
	{
		_o.Type = Type;
		_o.SyncBlockGroups = new List<ISyncBlockGroupT>();
		for (int i = 0; i < SyncBlockGroupsLength; i++)
		{
			_o.SyncBlockGroups.Add(SyncBlockGroups(i).HasValue ? SyncBlockGroups(i).Value.UnPack() : null);
		}
	}

	public static Offset<ILevelPlaySyncBlockContext> Pack(FlatBufferBuilder builder, ILevelPlaySyncBlockContextT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset syncBlockGroupsOffset = default;
		if (_o.SyncBlockGroups != null)
		{
			Offset<ISyncBlockGroup>[] array = new Offset<ISyncBlockGroup>[_o.SyncBlockGroups.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISyncBlockGroup.Pack(builder, _o.SyncBlockGroups[i]);
			}
			syncBlockGroupsOffset = CreateSyncBlockGroupsVector(builder, array);
		}
		return CreateILevelPlaySyncBlockContext(builder, _o.Type, syncBlockGroupsOffset);
	}
}
