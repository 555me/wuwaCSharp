using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAddPlayBubble : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityIdsLength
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

	public float EnterRadius
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float LeaveRadius
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool IsRangeFollowEntity
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IBubbleIndex? Flow
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IBubbleIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int WaitTime
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool RedDot
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsAudioOccludedByScene
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IBubbleRangeCylinderConfig? TriggerCylinderConfig
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IBubbleRangeCylinderConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsPlayMouthAnim
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(24);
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

	public static IAddPlayBubble GetRootAsIAddPlayBubble(ByteBuffer _bb)
	{
		return GetRootAsIAddPlayBubble(_bb, default);
	}

	public static IAddPlayBubble GetRootAsIAddPlayBubble(ByteBuffer _bb, IAddPlayBubble obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAddPlayBubble __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetEntityIdsArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public static Offset<IAddPlayBubble> CreateIAddPlayBubble(FlatBufferBuilder builder, VectorOffset EntityIdsOffset = default(VectorOffset), float EnterRadius = 0f, float LeaveRadius = 0f, bool IsRangeFollowEntity = false, Offset<IBubbleIndex> FlowOffset = default(Offset<IBubbleIndex>), int WaitTime = 0, bool RedDot = false, bool IsAudioOccludedByScene = false, Offset<IBubbleRangeCylinderConfig> TriggerCylinderConfigOffset = default(Offset<IBubbleRangeCylinderConfig>), bool IsPlayMouthAnim = false, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddTriggerCylinderConfig(builder, TriggerCylinderConfigOffset);
		AddWaitTime(builder, WaitTime);
		AddFlow(builder, FlowOffset);
		AddLeaveRadius(builder, LeaveRadius);
		AddEnterRadius(builder, EnterRadius);
		AddEntityIds(builder, EntityIdsOffset);
		AddNullMask(builder, NullMask);
		AddIsPlayMouthAnim(builder, IsPlayMouthAnim);
		AddIsAudioOccludedByScene(builder, IsAudioOccludedByScene);
		AddRedDot(builder, RedDot);
		AddIsRangeFollowEntity(builder, IsRangeFollowEntity);
		return EndIAddPlayBubble(builder);
	}

	public static void StartIAddPlayBubble(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddEntityIds(FlatBufferBuilder builder, VectorOffset entityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entityIdsOffset.Value, 0);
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

	public static void AddEnterRadius(FlatBufferBuilder builder, float enterRadius)
	{
		builder.AddFloat(1, enterRadius, 0.0);
	}

	public static void AddLeaveRadius(FlatBufferBuilder builder, float leaveRadius)
	{
		builder.AddFloat(2, leaveRadius, 0.0);
	}

	public static void AddIsRangeFollowEntity(FlatBufferBuilder builder, bool isRangeFollowEntity)
	{
		builder.AddBool(3, isRangeFollowEntity, false);
	}

	public static void AddFlow(FlatBufferBuilder builder, Offset<IBubbleIndex> flowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, flowOffset.Value, 0);
	}

	public static void AddWaitTime(FlatBufferBuilder builder, int waitTime)
	{
		builder.AddInt(5, waitTime, 0);
	}

	public static void AddRedDot(FlatBufferBuilder builder, bool redDot)
	{
		builder.AddBool(6, redDot, false);
	}

	public static void AddIsAudioOccludedByScene(FlatBufferBuilder builder, bool isAudioOccludedByScene)
	{
		builder.AddBool(7, isAudioOccludedByScene, false);
	}

	public static void AddTriggerCylinderConfig(FlatBufferBuilder builder, Offset<IBubbleRangeCylinderConfig> triggerCylinderConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, triggerCylinderConfigOffset.Value, 0);
	}

	public static void AddIsPlayMouthAnim(FlatBufferBuilder builder, bool isPlayMouthAnim)
	{
		builder.AddBool(9, isPlayMouthAnim, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(10, nullMask, (byte)0);
	}

	public static Offset<IAddPlayBubble> EndIAddPlayBubble(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAddPlayBubble>(builder.EndTable());
	}

	public IAddPlayBubbleT UnPack()
	{
		IAddPlayBubbleT addPlayBubbleT = new IAddPlayBubbleT();
		UnPackTo(addPlayBubbleT);
		return addPlayBubbleT;
	}

	public void UnPackTo(IAddPlayBubbleT _o)
	{
		_o.EntityIds = new List<int>();
		for (int i = 0; i < EntityIdsLength; i++)
		{
			_o.EntityIds.Add(EntityIds(i));
		}
		_o.EnterRadius = EnterRadius;
		_o.LeaveRadius = LeaveRadius;
		_o.IsRangeFollowEntity = IsRangeFollowEntity;
		_o.Flow = (Flow.HasValue ? Flow.Value.UnPack() : null);
		_o.WaitTime = WaitTime;
		_o.RedDot = RedDot;
		_o.IsAudioOccludedByScene = IsAudioOccludedByScene;
		_o.TriggerCylinderConfig = (TriggerCylinderConfig.HasValue ? TriggerCylinderConfig.Value.UnPack() : null);
		_o.IsPlayMouthAnim = IsPlayMouthAnim;
		_o.NullMask = NullMask;
	}

	public static Offset<IAddPlayBubble> Pack(FlatBufferBuilder builder, IAddPlayBubbleT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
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
		Offset<IBubbleIndex> flowOffset = ((_o.Flow == null) ? default(Offset<IBubbleIndex>) : IBubbleIndex.Pack(builder, _o.Flow));
		Offset<IBubbleRangeCylinderConfig> triggerCylinderConfigOffset = ((_o.TriggerCylinderConfig == null) ? default(Offset<IBubbleRangeCylinderConfig>) : IBubbleRangeCylinderConfig.Pack(builder, _o.TriggerCylinderConfig));
		return CreateIAddPlayBubble(builder, entityIdsOffset, _o.EnterRadius, _o.LeaveRadius, _o.IsRangeFollowEntity, flowOffset, _o.WaitTime, _o.RedDot, _o.IsAudioOccludedByScene, triggerCylinderConfigOffset, _o.IsPlayMouthAnim, _o.NullMask);
	}
}
