using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetMonsterMoveTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExecBattleActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExecBattleActionType.SetBattleTags;
			}
			return (EExecBattleActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetEntityId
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

	public EMoveEvent MoveEvent
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EMoveEvent.Walk;
			}
			return (EMoveEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MonsterEntityIdsLength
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

	public static ISetMonsterMoveTarget GetRootAsISetMonsterMoveTarget(ByteBuffer _bb)
	{
		return GetRootAsISetMonsterMoveTarget(_bb, default);
	}

	public static ISetMonsterMoveTarget GetRootAsISetMonsterMoveTarget(ByteBuffer _bb, ISetMonsterMoveTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetMonsterMoveTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int MonsterEntityIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMonsterEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetMonsterEntityIdsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<ISetMonsterMoveTarget> CreateISetMonsterMoveTarget(FlatBufferBuilder builder, EExecBattleActionType Type = EExecBattleActionType.SetBattleTags, int TargetEntityId = 0, EMoveEvent MoveEvent = EMoveEvent.Walk, VectorOffset MonsterEntityIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMonsterEntityIds(builder, MonsterEntityIdsOffset);
		AddTargetEntityId(builder, TargetEntityId);
		AddNullMask(builder, NullMask);
		AddMoveEvent(builder, MoveEvent);
		AddType(builder, Type);
		return EndISetMonsterMoveTarget(builder);
	}

	public static void StartISetMonsterMoveTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EExecBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetEntityId(FlatBufferBuilder builder, int targetEntityId)
	{
		builder.AddInt(1, targetEntityId, 0);
	}

	public static void AddMoveEvent(FlatBufferBuilder builder, EMoveEvent moveEvent)
	{
		builder.AddByte(2, (byte)moveEvent, (byte)0);
	}

	public static void AddMonsterEntityIds(FlatBufferBuilder builder, VectorOffset monsterEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, monsterEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateMonsterEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMonsterEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ISetMonsterMoveTarget> EndISetMonsterMoveTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetMonsterMoveTarget>(builder.EndTable());
	}

	public ISetMonsterMoveTargetT UnPack()
	{
		ISetMonsterMoveTargetT setMonsterMoveTargetT = new ISetMonsterMoveTargetT();
		UnPackTo(setMonsterMoveTargetT);
		return setMonsterMoveTargetT;
	}

	public void UnPackTo(ISetMonsterMoveTargetT _o)
	{
		_o.Type = Type;
		_o.TargetEntityId = TargetEntityId;
		_o.MoveEvent = MoveEvent;
		_o.MonsterEntityIds = new List<int>();
		for (int i = 0; i < MonsterEntityIdsLength; i++)
		{
			_o.MonsterEntityIds.Add(MonsterEntityIds(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISetMonsterMoveTarget> Pack(FlatBufferBuilder builder, ISetMonsterMoveTargetT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset monsterEntityIdsOffset = default;
		if (_o.MonsterEntityIds != null)
		{
			int[] data = _o.MonsterEntityIds.ToArray();
			monsterEntityIdsOffset = CreateMonsterEntityIdsVector(builder, data);
		}
		return CreateISetMonsterMoveTarget(builder, _o.Type, _o.TargetEntityId, _o.MoveEvent, monsterEntityIdsOffset, _o.NullMask);
	}
}
