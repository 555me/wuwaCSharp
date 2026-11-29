using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.SyncBlock;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlayList : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LevelPlaysLength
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

	public int _Selected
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

	public bool _IsSelectBt
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int _SyncBlockGroupsLength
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

	public static ILevelPlayList GetRootAsILevelPlayList(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayList(_bb, default);
	}

	public static ILevelPlayList GetRootAsILevelPlayList(ByteBuffer _bb, ILevelPlayList obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayList __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ILevelPlay? LevelPlays(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(ILevelPlay).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ISyncBlockGroup? _SyncBlockGroups(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(ISyncBlockGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelPlayList> CreateILevelPlayList(FlatBufferBuilder builder, VectorOffset LevelPlaysOffset = default(VectorOffset), int _selected = 0, bool _isSelectBt = false, VectorOffset _syncBlockGroupsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		Add_SyncBlockGroups(builder, _syncBlockGroupsOffset);
		Add_Selected(builder, _selected);
		AddLevelPlays(builder, LevelPlaysOffset);
		AddNullMask(builder, NullMask);
		Add_IsSelectBt(builder, _isSelectBt);
		return EndILevelPlayList(builder);
	}

	public static void StartILevelPlayList(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddLevelPlays(FlatBufferBuilder builder, VectorOffset levelPlaysOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, levelPlaysOffset.Value, 0);
	}

	public static VectorOffset CreateLevelPlaysVector(FlatBufferBuilder builder, Offset<ILevelPlay>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlaysVectorBlock(FlatBufferBuilder builder, Offset<ILevelPlay>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILevelPlay>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlaysVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILevelPlay>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILevelPlay>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlaysVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILevelPlay>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLevelPlaysVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void Add_Selected(FlatBufferBuilder builder, int _Selected)
	{
		builder.AddInt(1, _Selected, 0);
	}

	public static void Add_IsSelectBt(FlatBufferBuilder builder, bool _IsSelectBt)
	{
		builder.AddBool(2, _IsSelectBt, false);
	}

	public static void Add_SyncBlockGroups(FlatBufferBuilder builder, VectorOffset _SyncBlockGroupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, _SyncBlockGroupsOffset.Value, 0);
	}

	public static VectorOffset Create_SyncBlockGroupsVector(FlatBufferBuilder builder, Offset<ISyncBlockGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset Create_SyncBlockGroupsVectorBlock(FlatBufferBuilder builder, Offset<ISyncBlockGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISyncBlockGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_SyncBlockGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISyncBlockGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISyncBlockGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_SyncBlockGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISyncBlockGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void Start_SyncBlockGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ILevelPlayList> EndILevelPlayList(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayList>(builder.EndTable());
	}

	public ILevelPlayListT UnPack()
	{
		ILevelPlayListT levelPlayListT = new ILevelPlayListT();
		UnPackTo(levelPlayListT);
		return levelPlayListT;
	}

	public void UnPackTo(ILevelPlayListT _o)
	{
		_o.LevelPlays = new List<ILevelPlayT>();
		for (int i = 0; i < LevelPlaysLength; i++)
		{
			_o.LevelPlays.Add(LevelPlays(i).HasValue ? LevelPlays(i).Value.UnPack() : null);
		}
		_o._Selected = _Selected;
		_o._IsSelectBt = _IsSelectBt;
		_o._SyncBlockGroups = new List<ISyncBlockGroupT>();
		for (int j = 0; j < _SyncBlockGroupsLength; j++)
		{
			_o._SyncBlockGroups.Add(_SyncBlockGroups(j).HasValue ? _SyncBlockGroups(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ILevelPlayList> Pack(FlatBufferBuilder builder, ILevelPlayListT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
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
		VectorOffset levelPlaysOffset = default;
		if (_o.LevelPlays != null)
		{
			Offset<ILevelPlay>[] array = new Offset<ILevelPlay>[_o.LevelPlays.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ILevelPlay.Pack(builder, _o.LevelPlays[i]);
			}
			levelPlaysOffset = CreateLevelPlaysVector(builder, array);
		}
		VectorOffset syncBlockGroupsOffset = default;
		if (_o._SyncBlockGroups != null)
		{
			Offset<ISyncBlockGroup>[] array2 = new Offset<ISyncBlockGroup>[_o._SyncBlockGroups.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = ISyncBlockGroup.Pack(builder, _o._SyncBlockGroups[j]);
			}
			syncBlockGroupsOffset = Create_SyncBlockGroupsVector(builder, array2);
		}
		return CreateILevelPlayList(builder, levelPlaysOffset, _o._Selected, _o._IsSelectBt, syncBlockGroupsOffset, _o.NullMask);
	}
}
