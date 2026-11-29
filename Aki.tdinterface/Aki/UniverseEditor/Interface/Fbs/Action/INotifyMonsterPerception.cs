using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INotifyMonsterPerception : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetBattleStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetBattleStateType.SetBattleTag;
			}
			return (ESetBattleStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityIdsLength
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

	public TBattleStatePerceptionBehavior PerceptionBehaviorOptionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TBattleStatePerceptionBehavior.NONE;
			}
			return (TBattleStatePerceptionBehavior)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INotifyMonsterPerception GetRootAsINotifyMonsterPerception(ByteBuffer _bb)
	{
		return GetRootAsINotifyMonsterPerception(_bb, default);
	}

	public static INotifyMonsterPerception GetRootAsINotifyMonsterPerception(ByteBuffer _bb, INotifyMonsterPerception obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INotifyMonsterPerception __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetEntityIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public TTable? PerceptionBehaviorOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPerceptionNotifyGatherToEntity PerceptionBehaviorOptionAsIPerceptionNotifyGatherToEntity()
	{
		return this.PerceptionBehaviorOption<IPerceptionNotifyGatherToEntity>().Value;
	}

	public IPerceptionNotifyGatherToPlayer PerceptionBehaviorOptionAsIPerceptionNotifyGatherToPlayer()
	{
		return this.PerceptionBehaviorOption<IPerceptionNotifyGatherToPlayer>().Value;
	}

	public static Offset<INotifyMonsterPerception> CreateINotifyMonsterPerception(FlatBufferBuilder builder, ESetBattleStateType Type = ESetBattleStateType.SetBattleTag, VectorOffset EntityIdsOffset = default(VectorOffset), TBattleStatePerceptionBehavior PerceptionBehaviorOption_type = TBattleStatePerceptionBehavior.NONE, int PerceptionBehaviorOptionOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPerceptionBehaviorOption(builder, PerceptionBehaviorOptionOffset);
		AddEntityIds(builder, EntityIdsOffset);
		AddPerceptionBehaviorOptionType(builder, PerceptionBehaviorOption_type);
		AddType(builder, Type);
		return EndINotifyMonsterPerception(builder);
	}

	public static void StartINotifyMonsterPerception(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESetBattleStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityIds(FlatBufferBuilder builder, VectorOffset entityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, entityIdsOffset.Value, 0);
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

	public static void AddPerceptionBehaviorOptionType(FlatBufferBuilder builder, TBattleStatePerceptionBehavior perceptionBehaviorOptionType)
	{
		builder.AddByte(2, (byte)perceptionBehaviorOptionType, (byte)0);
	}

	public static void AddPerceptionBehaviorOption(FlatBufferBuilder builder, int perceptionBehaviorOptionOffset)
	{
		builder.AddOffset(3, perceptionBehaviorOptionOffset, 0);
	}

	public static Offset<INotifyMonsterPerception> EndINotifyMonsterPerception(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INotifyMonsterPerception>(builder.EndTable());
	}

	public INotifyMonsterPerceptionT UnPack()
	{
		INotifyMonsterPerceptionT notifyMonsterPerceptionT = new INotifyMonsterPerceptionT();
		UnPackTo(notifyMonsterPerceptionT);
		return notifyMonsterPerceptionT;
	}

	public void UnPackTo(INotifyMonsterPerceptionT _o)
	{
		_o.Type = Type;
		_o.EntityIds = new List<int>();
		for (int i = 0; i < EntityIdsLength; i++)
		{
			_o.EntityIds.Add(EntityIds(i));
		}
		_o.PerceptionBehaviorOption = new TBattleStatePerceptionBehaviorUnion();
		_o.PerceptionBehaviorOption.Type = PerceptionBehaviorOptionType;
		switch (PerceptionBehaviorOptionType)
		{
		case TBattleStatePerceptionBehavior.IPerceptionNotifyGatherToEntity:
			_o.PerceptionBehaviorOption.Value = (this.PerceptionBehaviorOption<IPerceptionNotifyGatherToEntity>().HasValue ? this.PerceptionBehaviorOption<IPerceptionNotifyGatherToEntity>().Value.UnPack() : null);
			break;
		case TBattleStatePerceptionBehavior.IPerceptionNotifyGatherToPlayer:
			_o.PerceptionBehaviorOption.Value = (this.PerceptionBehaviorOption<IPerceptionNotifyGatherToPlayer>().HasValue ? this.PerceptionBehaviorOption<IPerceptionNotifyGatherToPlayer>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<INotifyMonsterPerception> Pack(FlatBufferBuilder builder, INotifyMonsterPerceptionT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset entityIdsOffset = default;
		if (_o.EntityIds != null)
		{
			int[] data = _o.EntityIds.ToArray();
			entityIdsOffset = CreateEntityIdsVector(builder, data);
		}
		TBattleStatePerceptionBehavior perceptionBehaviorOption_type = ((_o.PerceptionBehaviorOption != null) ? _o.PerceptionBehaviorOption.Type : TBattleStatePerceptionBehavior.NONE);
		int perceptionBehaviorOptionOffset = ((_o.PerceptionBehaviorOption != null) ? TBattleStatePerceptionBehaviorUnion.Pack(builder, _o.PerceptionBehaviorOption) : 0);
		return CreateINotifyMonsterPerception(builder, _o.Type, entityIdsOffset, perceptionBehaviorOption_type, perceptionBehaviorOptionOffset);
	}
}
