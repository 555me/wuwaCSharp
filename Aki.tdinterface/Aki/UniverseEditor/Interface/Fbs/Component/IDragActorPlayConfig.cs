using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDragActorPlayConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IActorRef? DraggableActor
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IActorRef).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string DragAkEvent
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int EffectSplineEntityId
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

	public int SplineEntityId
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

	public string Sequence
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float MaxPlaySpeed
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Stiffness
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Damping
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

	public int KeyPointsLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string DraggableActorEffectDa
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IgnoreRotation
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

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EDragHintType DragHintType
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return EDragHintType.Horizontal;
			}
			return (EDragHintType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(30);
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

	public static IDragActorPlayConfig GetRootAsIDragActorPlayConfig(ByteBuffer _bb)
	{
		return GetRootAsIDragActorPlayConfig(_bb, default);
	}

	public static IDragActorPlayConfig GetRootAsIDragActorPlayConfig(ByteBuffer _bb, IDragActorPlayConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDragActorPlayConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDragAkEventBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDragAkEventArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetSequenceBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetSequenceArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public IDragActorPlayKeyPointConfig? KeyPoints(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(IDragActorPlayKeyPointConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDraggableActorEffectDaBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetDraggableActorEffectDaArray()
	{
		return __p.__vector_as_array<byte>(22);
	}

	public static Offset<IDragActorPlayConfig> CreateIDragActorPlayConfig(FlatBufferBuilder builder, Offset<IActorRef> DraggableActorOffset = default(Offset<IActorRef>), StringOffset DragAkEventOffset = default(StringOffset), int EffectSplineEntityId = 0, int SplineEntityId = 0, StringOffset SequenceOffset = default(StringOffset), float MaxPlaySpeed = 0f, float Stiffness = 0f, float Damping = 0f, VectorOffset KeyPointsOffset = default(VectorOffset), StringOffset DraggableActorEffectDaOffset = default(StringOffset), bool IgnoreRotation = false, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), EDragHintType DragHintType = EDragHintType.Horizontal, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(14);
		AddCondition(builder, ConditionOffset);
		AddDraggableActorEffectDa(builder, DraggableActorEffectDaOffset);
		AddKeyPoints(builder, KeyPointsOffset);
		AddDamping(builder, Damping);
		AddStiffness(builder, Stiffness);
		AddMaxPlaySpeed(builder, MaxPlaySpeed);
		AddSequence(builder, SequenceOffset);
		AddSplineEntityId(builder, SplineEntityId);
		AddEffectSplineEntityId(builder, EffectSplineEntityId);
		AddDragAkEvent(builder, DragAkEventOffset);
		AddDraggableActor(builder, DraggableActorOffset);
		AddNullMask(builder, NullMask);
		AddDragHintType(builder, DragHintType);
		AddIgnoreRotation(builder, IgnoreRotation);
		return EndIDragActorPlayConfig(builder);
	}

	public static void StartIDragActorPlayConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(14);
	}

	public static void AddDraggableActor(FlatBufferBuilder builder, Offset<IActorRef> draggableActorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, draggableActorOffset.Value, 0);
	}

	public static void AddDragAkEvent(FlatBufferBuilder builder, StringOffset dragAkEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, dragAkEventOffset.Value, 0);
	}

	public static void AddEffectSplineEntityId(FlatBufferBuilder builder, int effectSplineEntityId)
	{
		builder.AddInt(2, effectSplineEntityId, 0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(3, splineEntityId, 0);
	}

	public static void AddSequence(FlatBufferBuilder builder, StringOffset sequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, sequenceOffset.Value, 0);
	}

	public static void AddMaxPlaySpeed(FlatBufferBuilder builder, float maxPlaySpeed)
	{
		builder.AddFloat(5, maxPlaySpeed, 0.0);
	}

	public static void AddStiffness(FlatBufferBuilder builder, float stiffness)
	{
		builder.AddFloat(6, stiffness, 0.0);
	}

	public static void AddDamping(FlatBufferBuilder builder, float damping)
	{
		builder.AddFloat(7, damping, 0.0);
	}

	public static void AddKeyPoints(FlatBufferBuilder builder, VectorOffset keyPointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, keyPointsOffset.Value, 0);
	}

	public static VectorOffset CreateKeyPointsVector(FlatBufferBuilder builder, Offset<IDragActorPlayKeyPointConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateKeyPointsVectorBlock(FlatBufferBuilder builder, Offset<IDragActorPlayKeyPointConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDragActorPlayKeyPointConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateKeyPointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDragActorPlayKeyPointConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDragActorPlayKeyPointConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateKeyPointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDragActorPlayKeyPointConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartKeyPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDraggableActorEffectDa(FlatBufferBuilder builder, StringOffset draggableActorEffectDaOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, draggableActorEffectDaOffset.Value, 0);
	}

	public static void AddIgnoreRotation(FlatBufferBuilder builder, bool ignoreRotation)
	{
		builder.AddBool(10, ignoreRotation, false);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, conditionOffset.Value, 0);
	}

	public static void AddDragHintType(FlatBufferBuilder builder, EDragHintType dragHintType)
	{
		builder.AddByte(12, (byte)dragHintType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(13, nullMask, (byte)0);
	}

	public static Offset<IDragActorPlayConfig> EndIDragActorPlayConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDragActorPlayConfig>(builder.EndTable());
	}

	public IDragActorPlayConfigT UnPack()
	{
		IDragActorPlayConfigT dragActorPlayConfigT = new IDragActorPlayConfigT();
		UnPackTo(dragActorPlayConfigT);
		return dragActorPlayConfigT;
	}

	public void UnPackTo(IDragActorPlayConfigT _o)
	{
		_o.DraggableActor = (DraggableActor.HasValue ? DraggableActor.Value.UnPack() : null);
		_o.DragAkEvent = DragAkEvent;
		_o.EffectSplineEntityId = EffectSplineEntityId;
		_o.SplineEntityId = SplineEntityId;
		_o.Sequence = Sequence;
		_o.MaxPlaySpeed = MaxPlaySpeed;
		_o.Stiffness = Stiffness;
		_o.Damping = Damping;
		_o.KeyPoints = new List<IDragActorPlayKeyPointConfigT>();
		for (int i = 0; i < KeyPointsLength; i++)
		{
			_o.KeyPoints.Add(KeyPoints(i).HasValue ? KeyPoints(i).Value.UnPack() : null);
		}
		_o.DraggableActorEffectDa = DraggableActorEffectDa;
		_o.IgnoreRotation = IgnoreRotation;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.DragHintType = DragHintType;
		_o.NullMask = NullMask;
	}

	public static Offset<IDragActorPlayConfig> Pack(FlatBufferBuilder builder, IDragActorPlayConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActorRef> draggableActorOffset = ((_o.DraggableActor == null) ? default(Offset<IActorRef>) : IActorRef.Pack(builder, _o.DraggableActor));
		StringOffset dragAkEventOffset = ((_o.DragAkEvent == null) ? default(StringOffset) : builder.CreateString(_o.DragAkEvent));
		StringOffset sequenceOffset = ((_o.Sequence == null) ? default(StringOffset) : builder.CreateString(_o.Sequence));
		VectorOffset keyPointsOffset = default;
		if (_o.KeyPoints != null)
		{
			Offset<IDragActorPlayKeyPointConfig>[] array = new Offset<IDragActorPlayKeyPointConfig>[_o.KeyPoints.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDragActorPlayKeyPointConfig.Pack(builder, _o.KeyPoints[i]);
			}
			keyPointsOffset = CreateKeyPointsVector(builder, array);
		}
		StringOffset draggableActorEffectDaOffset = ((_o.DraggableActorEffectDa == null) ? default(StringOffset) : builder.CreateString(_o.DraggableActorEffectDa));
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		return CreateIDragActorPlayConfig(builder, draggableActorOffset, dragAkEventOffset, _o.EffectSplineEntityId, _o.SplineEntityId, sequenceOffset, _o.MaxPlaySpeed, _o.Stiffness, _o.Damping, keyPointsOffset, draggableActorEffectDaOffset, _o.IgnoreRotation, conditionOffset, _o.DragHintType, _o.NullMask);
	}
}
