using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFanComponent : IFlatbufferObject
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

	public EFanGearType GearType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EFanGearType.ReboundPlateGear;
			}
			return (EFanGearType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TFanInteractOption InteractTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TFanInteractOption.NONE;
			}
			return (TFanInteractOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string RotateActor
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string OffsetActor
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int CirclePerRound
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InitCircle
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TargetEntityId
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IFanEffectConfig? EffectConfig
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IFanEffectConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EffectByStateLength
	{
		get
		{
			int num = __p.__offset(26);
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
			int num = __p.__offset(28);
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

	public static IFanComponent GetRootAsIFanComponent(ByteBuffer _bb)
	{
		return GetRootAsIFanComponent(_bb, default);
	}

	public static IFanComponent GetRootAsIFanComponent(ByteBuffer _bb, IFanComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFanComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InteractType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFanInteractByFKey InteractTypeAsIFanInteractByFKey()
	{
		return this.InteractType<IFanInteractByFKey>().Value;
	}

	public IFanInteractByHit InteractTypeAsIFanInteractByHit()
	{
		return this.InteractType<IFanInteractByHit>().Value;
	}

	public Span<byte> GetRotateActorBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetRotateActorArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public Span<byte> GetOffsetActorBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetOffsetActorArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public IFanStateEffect? EffectByState(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(IFanStateEffect).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFanComponent> CreateIFanComponent(FlatBufferBuilder builder, bool Disabled = false, EFanGearType GearType = EFanGearType.ReboundPlateGear, TFanInteractOption InteractType_type = TFanInteractOption.NONE, int InteractTypeOffset = 0, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), StringOffset RotateActorOffset = default(StringOffset), StringOffset OffsetActorOffset = default(StringOffset), int CirclePerRound = 0, int InitCircle = 0, int TargetEntityId = 0, Offset<IFanEffectConfig> EffectConfigOffset = default(Offset<IFanEffectConfig>), VectorOffset EffectByStateOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddEffectByState(builder, EffectByStateOffset);
		AddEffectConfig(builder, EffectConfigOffset);
		AddTargetEntityId(builder, TargetEntityId);
		AddInitCircle(builder, InitCircle);
		AddCirclePerRound(builder, CirclePerRound);
		AddOffsetActor(builder, OffsetActorOffset);
		AddRotateActor(builder, RotateActorOffset);
		AddCondition(builder, ConditionOffset);
		AddInteractType(builder, InteractTypeOffset);
		AddNullMask(builder, NullMask);
		AddInteractTypeType(builder, InteractType_type);
		AddGearType(builder, GearType);
		AddDisabled(builder, Disabled);
		return EndIFanComponent(builder);
	}

	public static void StartIFanComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddGearType(FlatBufferBuilder builder, EFanGearType gearType)
	{
		builder.AddByte(1, (byte)gearType, (byte)0);
	}

	public static void AddInteractTypeType(FlatBufferBuilder builder, TFanInteractOption interactTypeType)
	{
		builder.AddByte(2, (byte)interactTypeType, (byte)0);
	}

	public static void AddInteractType(FlatBufferBuilder builder, int interactTypeOffset)
	{
		builder.AddOffset(3, interactTypeOffset, 0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, conditionOffset.Value, 0);
	}

	public static void AddRotateActor(FlatBufferBuilder builder, StringOffset rotateActorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, rotateActorOffset.Value, 0);
	}

	public static void AddOffsetActor(FlatBufferBuilder builder, StringOffset offsetActorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, offsetActorOffset.Value, 0);
	}

	public static void AddCirclePerRound(FlatBufferBuilder builder, int circlePerRound)
	{
		builder.AddInt(7, circlePerRound, 0);
	}

	public static void AddInitCircle(FlatBufferBuilder builder, int initCircle)
	{
		builder.AddInt(8, initCircle, 0);
	}

	public static void AddTargetEntityId(FlatBufferBuilder builder, int targetEntityId)
	{
		builder.AddInt(9, targetEntityId, 0);
	}

	public static void AddEffectConfig(FlatBufferBuilder builder, Offset<IFanEffectConfig> effectConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, effectConfigOffset.Value, 0);
	}

	public static void AddEffectByState(FlatBufferBuilder builder, VectorOffset effectByStateOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, effectByStateOffset.Value, 0);
	}

	public static VectorOffset CreateEffectByStateVector(FlatBufferBuilder builder, Offset<IFanStateEffect>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectByStateVectorBlock(FlatBufferBuilder builder, Offset<IFanStateEffect>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFanStateEffect>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectByStateVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFanStateEffect>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFanStateEffect>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectByStateVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFanStateEffect>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEffectByStateVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(12, nullMask, (byte)0);
	}

	public static Offset<IFanComponent> EndIFanComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFanComponent>(builder.EndTable());
	}

	public IFanComponentT UnPack()
	{
		IFanComponentT fanComponentT = new IFanComponentT();
		UnPackTo(fanComponentT);
		return fanComponentT;
	}

	public void UnPackTo(IFanComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.GearType = GearType;
		_o.InteractType = new TFanInteractOptionUnion();
		_o.InteractType.Type = InteractTypeType;
		switch (InteractTypeType)
		{
		case TFanInteractOption.IFanInteractByFKey:
			_o.InteractType.Value = (this.InteractType<IFanInteractByFKey>().HasValue ? this.InteractType<IFanInteractByFKey>().Value.UnPack() : null);
			break;
		case TFanInteractOption.IFanInteractByHit:
			_o.InteractType.Value = (this.InteractType<IFanInteractByHit>().HasValue ? this.InteractType<IFanInteractByHit>().Value.UnPack() : null);
			break;
		}
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.RotateActor = RotateActor;
		_o.OffsetActor = OffsetActor;
		_o.CirclePerRound = CirclePerRound;
		_o.InitCircle = InitCircle;
		_o.TargetEntityId = TargetEntityId;
		_o.EffectConfig = (EffectConfig.HasValue ? EffectConfig.Value.UnPack() : null);
		_o.EffectByState = new List<IFanStateEffectT>();
		for (int i = 0; i < EffectByStateLength; i++)
		{
			_o.EffectByState.Add(EffectByState(i).HasValue ? EffectByState(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IFanComponent> Pack(FlatBufferBuilder builder, IFanComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TFanInteractOption interactType_type = ((_o.InteractType != null) ? _o.InteractType.Type : TFanInteractOption.NONE);
		int interactTypeOffset = ((_o.InteractType != null) ? TFanInteractOptionUnion.Pack(builder, _o.InteractType) : 0);
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		StringOffset rotateActorOffset = ((_o.RotateActor == null) ? default(StringOffset) : builder.CreateString(_o.RotateActor));
		StringOffset offsetActorOffset = ((_o.OffsetActor == null) ? default(StringOffset) : builder.CreateString(_o.OffsetActor));
		Offset<IFanEffectConfig> effectConfigOffset = ((_o.EffectConfig == null) ? default(Offset<IFanEffectConfig>) : IFanEffectConfig.Pack(builder, _o.EffectConfig));
		VectorOffset effectByStateOffset = default;
		if (_o.EffectByState != null)
		{
			Offset<IFanStateEffect>[] array = new Offset<IFanStateEffect>[_o.EffectByState.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IFanStateEffect.Pack(builder, _o.EffectByState[i]);
			}
			effectByStateOffset = CreateEffectByStateVector(builder, array);
		}
		return CreateIFanComponent(builder, _o.Disabled, _o.GearType, interactType_type, interactTypeOffset, conditionOffset, rotateActorOffset, offsetActorOffset, _o.CirclePerRound, _o.InitCircle, _o.TargetEntityId, effectConfigOffset, effectByStateOffset, _o.NullMask);
	}
}
