using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IShowTimelineCheckpoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowTimelineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowTimelineType.Checkpoint;
			}
			return (EShowTimelineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsEnabled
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

	public int CheckpointId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ActiveRoleId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RoleStatesLength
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

	public int MonsterStatesLength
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

	public ICheckpointDisplay_Union DisplayConfigType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return ICheckpointDisplay_Union.NONE;
			}
			return (ICheckpointDisplay_Union)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string CustomName
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IPosA? PlayerPosition
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPosA? MonsterPosition
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IShowTimelineCheckpoint GetRootAsIShowTimelineCheckpoint(ByteBuffer _bb)
	{
		return GetRootAsIShowTimelineCheckpoint(_bb, default);
	}

	public static IShowTimelineCheckpoint GetRootAsIShowTimelineCheckpoint(ByteBuffer _bb, IShowTimelineCheckpoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTimelineCheckpoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IShowTimelineRoleState? RoleStates(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IShowTimelineRoleState).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IShowTimelineMonsterState? MonsterStates(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IShowTimelineMonsterState).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? DisplayConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICheckpointDisplay DisplayConfigAsICheckpointDisplay()
	{
		return this.DisplayConfig<ICheckpointDisplay>().Value;
	}

	public ICheckpointDisplayRole DisplayConfigAsICheckpointDisplayRole()
	{
		return this.DisplayConfig<ICheckpointDisplayRole>().Value;
	}

	public Span<byte> GetCustomNameBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetCustomNameArray()
	{
		return __p.__vector_as_array<byte>(20);
	}

	public static Offset<IShowTimelineCheckpoint> CreateIShowTimelineCheckpoint(FlatBufferBuilder builder, EShowTimelineType Type = EShowTimelineType.Checkpoint, bool IsEnabled = false, int CheckpointId = 0, int ActiveRoleId = 0, VectorOffset RoleStatesOffset = default(VectorOffset), VectorOffset MonsterStatesOffset = default(VectorOffset), ICheckpointDisplay_Union DisplayConfig_type = ICheckpointDisplay_Union.NONE, int DisplayConfigOffset = 0, StringOffset CustomNameOffset = default(StringOffset), Offset<IPosA> PlayerPositionOffset = default(Offset<IPosA>), Offset<IPosA> MonsterPositionOffset = default(Offset<IPosA>))
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddMonsterPosition(builder, MonsterPositionOffset);
		AddPlayerPosition(builder, PlayerPositionOffset);
		AddCustomName(builder, CustomNameOffset);
		AddDisplayConfig(builder, DisplayConfigOffset);
		AddMonsterStates(builder, MonsterStatesOffset);
		AddRoleStates(builder, RoleStatesOffset);
		AddActiveRoleId(builder, ActiveRoleId);
		AddCheckpointId(builder, CheckpointId);
		AddDisplayConfigType(builder, DisplayConfig_type);
		AddIsEnabled(builder, IsEnabled);
		AddType(builder, Type);
		return EndIShowTimelineCheckpoint(builder);
	}

	public static void StartIShowTimelineCheckpoint(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddType(FlatBufferBuilder builder, EShowTimelineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsEnabled(FlatBufferBuilder builder, bool isEnabled)
	{
		builder.AddBool(1, isEnabled, false);
	}

	public static void AddCheckpointId(FlatBufferBuilder builder, int checkpointId)
	{
		builder.AddInt(2, checkpointId, 0);
	}

	public static void AddActiveRoleId(FlatBufferBuilder builder, int activeRoleId)
	{
		builder.AddInt(3, activeRoleId, 0);
	}

	public static void AddRoleStates(FlatBufferBuilder builder, VectorOffset roleStatesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, roleStatesOffset.Value, 0);
	}

	public static VectorOffset CreateRoleStatesVector(FlatBufferBuilder builder, Offset<IShowTimelineRoleState>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleStatesVectorBlock(FlatBufferBuilder builder, Offset<IShowTimelineRoleState>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IShowTimelineRoleState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleStatesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IShowTimelineRoleState>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IShowTimelineRoleState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleStatesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IShowTimelineRoleState>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRoleStatesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddMonsterStates(FlatBufferBuilder builder, VectorOffset monsterStatesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, monsterStatesOffset.Value, 0);
	}

	public static VectorOffset CreateMonsterStatesVector(FlatBufferBuilder builder, Offset<IShowTimelineMonsterState>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterStatesVectorBlock(FlatBufferBuilder builder, Offset<IShowTimelineMonsterState>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IShowTimelineMonsterState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterStatesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IShowTimelineMonsterState>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IShowTimelineMonsterState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterStatesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IShowTimelineMonsterState>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMonsterStatesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDisplayConfigType(FlatBufferBuilder builder, ICheckpointDisplay_Union displayConfigType)
	{
		builder.AddByte(6, (byte)displayConfigType, (byte)0);
	}

	public static void AddDisplayConfig(FlatBufferBuilder builder, int displayConfigOffset)
	{
		builder.AddOffset(7, displayConfigOffset, 0);
	}

	public static void AddCustomName(FlatBufferBuilder builder, StringOffset customNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, customNameOffset.Value, 0);
	}

	public static void AddPlayerPosition(FlatBufferBuilder builder, Offset<IPosA> playerPositionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, playerPositionOffset.Value, 0);
	}

	public static void AddMonsterPosition(FlatBufferBuilder builder, Offset<IPosA> monsterPositionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, monsterPositionOffset.Value, 0);
	}

	public static Offset<IShowTimelineCheckpoint> EndIShowTimelineCheckpoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTimelineCheckpoint>(builder.EndTable());
	}

	public IShowTimelineCheckpointT UnPack()
	{
		IShowTimelineCheckpointT showTimelineCheckpointT = new IShowTimelineCheckpointT();
		UnPackTo(showTimelineCheckpointT);
		return showTimelineCheckpointT;
	}

	public void UnPackTo(IShowTimelineCheckpointT _o)
	{
		_o.Type = Type;
		_o.IsEnabled = IsEnabled;
		_o.CheckpointId = CheckpointId;
		_o.ActiveRoleId = ActiveRoleId;
		_o.RoleStates = new List<IShowTimelineRoleStateT>();
		for (int i = 0; i < RoleStatesLength; i++)
		{
			_o.RoleStates.Add(RoleStates(i).HasValue ? RoleStates(i).Value.UnPack() : null);
		}
		_o.MonsterStates = new List<IShowTimelineMonsterStateT>();
		for (int j = 0; j < MonsterStatesLength; j++)
		{
			_o.MonsterStates.Add(MonsterStates(j).HasValue ? MonsterStates(j).Value.UnPack() : null);
		}
		_o.DisplayConfig = new ICheckpointDisplay_UnionUnion();
		_o.DisplayConfig.Type = DisplayConfigType;
		switch (DisplayConfigType)
		{
		case ICheckpointDisplay_Union.ICheckpointDisplay:
			_o.DisplayConfig.Value = (this.DisplayConfig<ICheckpointDisplay>().HasValue ? this.DisplayConfig<ICheckpointDisplay>().Value.UnPack() : null);
			break;
		case ICheckpointDisplay_Union.ICheckpointDisplayRole:
			_o.DisplayConfig.Value = (this.DisplayConfig<ICheckpointDisplayRole>().HasValue ? this.DisplayConfig<ICheckpointDisplayRole>().Value.UnPack() : null);
			break;
		}
		_o.CustomName = CustomName;
		_o.PlayerPosition = (PlayerPosition.HasValue ? PlayerPosition.Value.UnPack() : null);
		_o.MonsterPosition = (MonsterPosition.HasValue ? MonsterPosition.Value.UnPack() : null);
	}

	public static Offset<IShowTimelineCheckpoint> Pack(FlatBufferBuilder builder, IShowTimelineCheckpointT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset roleStatesOffset = default;
		if (_o.RoleStates != null)
		{
			Offset<IShowTimelineRoleState>[] array = new Offset<IShowTimelineRoleState>[_o.RoleStates.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IShowTimelineRoleState.Pack(builder, _o.RoleStates[i]);
			}
			roleStatesOffset = CreateRoleStatesVector(builder, array);
		}
		VectorOffset monsterStatesOffset = default;
		if (_o.MonsterStates != null)
		{
			Offset<IShowTimelineMonsterState>[] array2 = new Offset<IShowTimelineMonsterState>[_o.MonsterStates.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IShowTimelineMonsterState.Pack(builder, _o.MonsterStates[j]);
			}
			monsterStatesOffset = CreateMonsterStatesVector(builder, array2);
		}
		ICheckpointDisplay_Union displayConfig_type = ((_o.DisplayConfig != null) ? _o.DisplayConfig.Type : ICheckpointDisplay_Union.NONE);
		int displayConfigOffset = ((_o.DisplayConfig != null) ? ICheckpointDisplay_UnionUnion.Pack(builder, _o.DisplayConfig) : 0);
		StringOffset customNameOffset = ((_o.CustomName == null) ? default(StringOffset) : builder.CreateString(_o.CustomName));
		Offset<IPosA> playerPositionOffset = ((_o.PlayerPosition == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.PlayerPosition));
		Offset<IPosA> monsterPositionOffset = ((_o.MonsterPosition == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.MonsterPosition));
		return CreateIShowTimelineCheckpoint(builder, _o.Type, _o.IsEnabled, _o.CheckpointId, _o.ActiveRoleId, roleStatesOffset, monsterStatesOffset, displayConfig_type, displayConfigOffset, customNameOffset, playerPositionOffset, monsterPositionOffset);
	}
}
