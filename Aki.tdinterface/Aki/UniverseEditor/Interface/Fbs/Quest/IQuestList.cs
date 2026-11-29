using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.SyncBlock;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestList : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int QuestsLength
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

	public static IQuestList GetRootAsIQuestList(ByteBuffer _bb)
	{
		return GetRootAsIQuestList(_bb, default);
	}

	public static IQuestList GetRootAsIQuestList(ByteBuffer _bb, IQuestList obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestList __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IQuest? Quests(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IQuest).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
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

	public static Offset<IQuestList> CreateIQuestList(FlatBufferBuilder builder, VectorOffset QuestsOffset = default(VectorOffset), int _selected = 0, bool _isSelectBt = false, VectorOffset _syncBlockGroupsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		Add_SyncBlockGroups(builder, _syncBlockGroupsOffset);
		Add_Selected(builder, _selected);
		AddQuests(builder, QuestsOffset);
		AddNullMask(builder, NullMask);
		Add_IsSelectBt(builder, _isSelectBt);
		return EndIQuestList(builder);
	}

	public static void StartIQuestList(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddQuests(FlatBufferBuilder builder, VectorOffset questsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, questsOffset.Value, 0);
	}

	public static VectorOffset CreateQuestsVector(FlatBufferBuilder builder, Offset<IQuest>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestsVectorBlock(FlatBufferBuilder builder, Offset<IQuest>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IQuest>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IQuest>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IQuest>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IQuest>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartQuestsVector(FlatBufferBuilder builder, int numElems)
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

	public static Offset<IQuestList> EndIQuestList(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestList>(builder.EndTable());
	}

	public IQuestListT UnPack()
	{
		IQuestListT questListT = new IQuestListT();
		UnPackTo(questListT);
		return questListT;
	}

	public void UnPackTo(IQuestListT _o)
	{
		_o.Quests = new List<IQuestT>();
		for (int i = 0; i < QuestsLength; i++)
		{
			_o.Quests.Add(Quests(i).HasValue ? Quests(i).Value.UnPack() : null);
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

	public static Offset<IQuestList> Pack(FlatBufferBuilder builder, IQuestListT _o)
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
		VectorOffset questsOffset = default;
		if (_o.Quests != null)
		{
			Offset<IQuest>[] array = new Offset<IQuest>[_o.Quests.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IQuest.Pack(builder, _o.Quests[i]);
			}
			questsOffset = CreateQuestsVector(builder, array);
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
		return CreateIQuestList(builder, questsOffset, _o._Selected, _o._IsSelectBt, syncBlockGroupsOffset, _o.NullMask);
	}
}
