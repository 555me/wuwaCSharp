using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBubbleComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int NpcIdsLength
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

	public float EnterRange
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

	public float LeaveRange
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int FlowsLength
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

	public int TimberId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float Scale
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool IsAudioOccludedByScene
	{
		get
		{
			int num = __p.__offset(20);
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
			int num = __p.__offset(22);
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
			int num = __p.__offset(24);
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
			int num = __p.__offset(26);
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

	public static IBubbleComponent GetRootAsIBubbleComponent(ByteBuffer _bb)
	{
		return GetRootAsIBubbleComponent(_bb, default);
	}

	public static IBubbleComponent GetRootAsIBubbleComponent(ByteBuffer _bb, IBubbleComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBubbleComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int NpcIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetNpcIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetNpcIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public IConditionBubbleData? Flows(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionBubbleData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IBubbleComponent> CreateIBubbleComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset NpcIdsOffset = default(VectorOffset), float EnterRange = 0f, float LeaveRange = 0f, bool IsRangeFollowEntity = false, VectorOffset FlowsOffset = default(VectorOffset), int TimberId = 0, float Scale = 0f, bool IsAudioOccludedByScene = false, Offset<IBubbleRangeCylinderConfig> TriggerCylinderConfigOffset = default(Offset<IBubbleRangeCylinderConfig>), bool IsPlayMouthAnim = false, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(12);
		AddTriggerCylinderConfig(builder, TriggerCylinderConfigOffset);
		AddScale(builder, Scale);
		AddTimberId(builder, TimberId);
		AddFlows(builder, FlowsOffset);
		AddLeaveRange(builder, LeaveRange);
		AddEnterRange(builder, EnterRange);
		AddNpcIds(builder, NpcIdsOffset);
		AddNullMask(builder, NullMask);
		AddIsPlayMouthAnim(builder, IsPlayMouthAnim);
		AddIsAudioOccludedByScene(builder, IsAudioOccludedByScene);
		AddIsRangeFollowEntity(builder, IsRangeFollowEntity);
		AddDisabled(builder, Disabled);
		return EndIBubbleComponent(builder);
	}

	public static void StartIBubbleComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(12);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddNpcIds(FlatBufferBuilder builder, VectorOffset npcIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, npcIdsOffset.Value, 0);
	}

	public static VectorOffset CreateNpcIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNpcIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEnterRange(FlatBufferBuilder builder, float enterRange)
	{
		builder.AddFloat(2, enterRange, 0.0);
	}

	public static void AddLeaveRange(FlatBufferBuilder builder, float leaveRange)
	{
		builder.AddFloat(3, leaveRange, 0.0);
	}

	public static void AddIsRangeFollowEntity(FlatBufferBuilder builder, bool isRangeFollowEntity)
	{
		builder.AddBool(4, isRangeFollowEntity, false);
	}

	public static void AddFlows(FlatBufferBuilder builder, VectorOffset flowsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, flowsOffset.Value, 0);
	}

	public static VectorOffset CreateFlowsVector(FlatBufferBuilder builder, Offset<IConditionBubbleData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowsVectorBlock(FlatBufferBuilder builder, Offset<IConditionBubbleData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionBubbleData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionBubbleData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionBubbleData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionBubbleData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFlowsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTimberId(FlatBufferBuilder builder, int timberId)
	{
		builder.AddInt(6, timberId, 0);
	}

	public static void AddScale(FlatBufferBuilder builder, float scale)
	{
		builder.AddFloat(7, scale, 0.0);
	}

	public static void AddIsAudioOccludedByScene(FlatBufferBuilder builder, bool isAudioOccludedByScene)
	{
		builder.AddBool(8, isAudioOccludedByScene, false);
	}

	public static void AddTriggerCylinderConfig(FlatBufferBuilder builder, Offset<IBubbleRangeCylinderConfig> triggerCylinderConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, triggerCylinderConfigOffset.Value, 0);
	}

	public static void AddIsPlayMouthAnim(FlatBufferBuilder builder, bool isPlayMouthAnim)
	{
		builder.AddBool(10, isPlayMouthAnim, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(11, nullMask, (byte)0);
	}

	public static Offset<IBubbleComponent> EndIBubbleComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBubbleComponent>(builder.EndTable());
	}

	public IBubbleComponentT UnPack()
	{
		IBubbleComponentT bubbleComponentT = new IBubbleComponentT();
		UnPackTo(bubbleComponentT);
		return bubbleComponentT;
	}

	public void UnPackTo(IBubbleComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.NpcIds = new List<int>();
		for (int i = 0; i < NpcIdsLength; i++)
		{
			_o.NpcIds.Add(NpcIds(i));
		}
		_o.EnterRange = EnterRange;
		_o.LeaveRange = LeaveRange;
		_o.IsRangeFollowEntity = IsRangeFollowEntity;
		_o.Flows = new List<IConditionBubbleDataT>();
		for (int j = 0; j < FlowsLength; j++)
		{
			_o.Flows.Add(Flows(j).HasValue ? Flows(j).Value.UnPack() : null);
		}
		_o.TimberId = TimberId;
		_o.Scale = Scale;
		_o.IsAudioOccludedByScene = IsAudioOccludedByScene;
		_o.TriggerCylinderConfig = (TriggerCylinderConfig.HasValue ? TriggerCylinderConfig.Value.UnPack() : null);
		_o.IsPlayMouthAnim = IsPlayMouthAnim;
		_o.NullMask = NullMask;
	}

	public static Offset<IBubbleComponent> Pack(FlatBufferBuilder builder, IBubbleComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset npcIdsOffset = default;
		if (_o.NpcIds != null)
		{
			int[] data = _o.NpcIds.ToArray();
			npcIdsOffset = CreateNpcIdsVector(builder, data);
		}
		VectorOffset flowsOffset = default;
		if (_o.Flows != null)
		{
			Offset<IConditionBubbleData>[] array = new Offset<IConditionBubbleData>[_o.Flows.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IConditionBubbleData.Pack(builder, _o.Flows[i]);
			}
			flowsOffset = CreateFlowsVector(builder, array);
		}
		Offset<IBubbleRangeCylinderConfig> triggerCylinderConfigOffset = ((_o.TriggerCylinderConfig == null) ? default(Offset<IBubbleRangeCylinderConfig>) : IBubbleRangeCylinderConfig.Pack(builder, _o.TriggerCylinderConfig));
		return CreateIBubbleComponent(builder, _o.Disabled, npcIdsOffset, _o.EnterRange, _o.LeaveRange, _o.IsRangeFollowEntity, flowsOffset, _o.TimberId, _o.Scale, _o.IsAudioOccludedByScene, triggerCylinderConfigOffset, _o.IsPlayMouthAnim, _o.NullMask);
	}
}
