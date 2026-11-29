using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFoxJumpInteractPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return (EExploreSkillInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LockConfigId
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

	public int ActionsLength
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

	public TFoxJumpInteractPointRelationType PositionConfigType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TFoxJumpInteractPointRelationType.NONE;
			}
			return (TFoxJumpInteractPointRelationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFoxJumpInteractPoint GetRootAsIFoxJumpInteractPoint(ByteBuffer _bb)
	{
		return GetRootAsIFoxJumpInteractPoint(_bb, default);
	}

	public static IFoxJumpInteractPoint GetRootAsIFoxJumpInteractPoint(ByteBuffer _bb, IFoxJumpInteractPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFoxJumpInteractPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? Actions(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? PositionConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFoxJumpPositionOnPathDrivenSpawnedActor PositionConfigAsIFoxJumpPositionOnPathDrivenSpawnedActor()
	{
		return this.PositionConfig<IFoxJumpPositionOnPathDrivenSpawnedActor>().Value;
	}

	public IFoxJumpPositionOnThisEntity PositionConfigAsIFoxJumpPositionOnThisEntity()
	{
		return this.PositionConfig<IFoxJumpPositionOnThisEntity>().Value;
	}

	public static Offset<IFoxJumpInteractPoint> CreateIFoxJumpInteractPoint(FlatBufferBuilder builder, EExploreSkillInteractType Type = EExploreSkillInteractType.PullGiant, int LockConfigId = 0, VectorOffset ActionsOffset = default(VectorOffset), TFoxJumpInteractPointRelationType PositionConfig_type = TFoxJumpInteractPointRelationType.NONE, int PositionConfigOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddPositionConfig(builder, PositionConfigOffset);
		AddActions(builder, ActionsOffset);
		AddLockConfigId(builder, LockConfigId);
		AddPositionConfigType(builder, PositionConfig_type);
		AddType(builder, Type);
		return EndIFoxJumpInteractPoint(builder);
	}

	public static void StartIFoxJumpInteractPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreSkillInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLockConfigId(FlatBufferBuilder builder, int lockConfigId)
	{
		builder.AddInt(1, lockConfigId, 0);
	}

	public static void AddActions(FlatBufferBuilder builder, VectorOffset actionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, actionsOffset.Value, 0);
	}

	public static VectorOffset CreateActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPositionConfigType(FlatBufferBuilder builder, TFoxJumpInteractPointRelationType positionConfigType)
	{
		builder.AddByte(3, (byte)positionConfigType, (byte)0);
	}

	public static void AddPositionConfig(FlatBufferBuilder builder, int positionConfigOffset)
	{
		builder.AddOffset(4, positionConfigOffset, 0);
	}

	public static Offset<IFoxJumpInteractPoint> EndIFoxJumpInteractPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFoxJumpInteractPoint>(builder.EndTable());
	}

	public IFoxJumpInteractPointT UnPack()
	{
		IFoxJumpInteractPointT foxJumpInteractPointT = new IFoxJumpInteractPointT();
		UnPackTo(foxJumpInteractPointT);
		return foxJumpInteractPointT;
	}

	public void UnPackTo(IFoxJumpInteractPointT _o)
	{
		_o.Type = Type;
		_o.LockConfigId = LockConfigId;
		_o.Actions = new List<IActionInfoT>();
		for (int i = 0; i < ActionsLength; i++)
		{
			_o.Actions.Add(Actions(i).HasValue ? Actions(i).Value.UnPack() : null);
		}
		_o.PositionConfig = new TFoxJumpInteractPointRelationTypeUnion();
		_o.PositionConfig.Type = PositionConfigType;
		switch (PositionConfigType)
		{
		case TFoxJumpInteractPointRelationType.IFoxJumpPositionOnPathDrivenSpawnedActor:
			_o.PositionConfig.Value = (this.PositionConfig<IFoxJumpPositionOnPathDrivenSpawnedActor>().HasValue ? this.PositionConfig<IFoxJumpPositionOnPathDrivenSpawnedActor>().Value.UnPack() : null);
			break;
		case TFoxJumpInteractPointRelationType.IFoxJumpPositionOnThisEntity:
			_o.PositionConfig.Value = (this.PositionConfig<IFoxJumpPositionOnThisEntity>().HasValue ? this.PositionConfig<IFoxJumpPositionOnThisEntity>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IFoxJumpInteractPoint> Pack(FlatBufferBuilder builder, IFoxJumpInteractPointT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset actionsOffset = default;
		if (_o.Actions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.Actions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.Actions[i]);
			}
			actionsOffset = CreateActionsVector(builder, array);
		}
		TFoxJumpInteractPointRelationType positionConfig_type = ((_o.PositionConfig != null) ? _o.PositionConfig.Type : TFoxJumpInteractPointRelationType.NONE);
		int positionConfigOffset = ((_o.PositionConfig != null) ? TFoxJumpInteractPointRelationTypeUnion.Pack(builder, _o.PositionConfig) : 0);
		return CreateIFoxJumpInteractPoint(builder, _o.Type, _o.LockConfigId, actionsOffset, positionConfig_type, positionConfigOffset);
	}
}
