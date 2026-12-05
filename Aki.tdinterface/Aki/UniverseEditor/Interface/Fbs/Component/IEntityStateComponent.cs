using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityStateComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string State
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

	public bool Disabled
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

	public IConditionGroup? StateChangeCondition
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int StateChangeBehaviorsLength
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

	public bool InstantActionsOnStateChange
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ILockConfig? LockConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ILockConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int StateConfigsLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CycleStatesLength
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

	public string PrefabPerformanceType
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

	public static IEntityStateComponent GetRootAsIEntityStateComponent(ByteBuffer _bb)
	{
		return GetRootAsIEntityStateComponent(_bb, default);
	}

	public static IEntityStateComponent GetRootAsIEntityStateComponent(ByteBuffer _bb, IEntityStateComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityStateComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTypeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTypeArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public IStateChangeBehavior? StateChangeBehaviors(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IStateChangeBehavior).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IStateConfig? StateConfigs(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(IStateConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string CycleStates(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetPrefabPerformanceTypeBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetPrefabPerformanceTypeArray()
	{
		return __p.__vector_as_array<byte>(22);
	}

	public static Offset<IEntityStateComponent> CreateIEntityStateComponent(FlatBufferBuilder builder, StringOffset TypeOffset = default(StringOffset), StringOffset StateOffset = default(StringOffset), bool Disabled = false, Offset<IConditionGroup> StateChangeConditionOffset = default(Offset<IConditionGroup>), VectorOffset StateChangeBehaviorsOffset = default(VectorOffset), bool InstantActionsOnStateChange = false, Offset<ILockConfig> LockConfigOffset = default(Offset<ILockConfig>), VectorOffset StateConfigsOffset = default(VectorOffset), VectorOffset CycleStatesOffset = default(VectorOffset), StringOffset PrefabPerformanceTypeOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddPrefabPerformanceType(builder, PrefabPerformanceTypeOffset);
		AddCycleStates(builder, CycleStatesOffset);
		AddStateConfigs(builder, StateConfigsOffset);
		AddLockConfig(builder, LockConfigOffset);
		AddStateChangeBehaviors(builder, StateChangeBehaviorsOffset);
		AddStateChangeCondition(builder, StateChangeConditionOffset);
		AddState(builder, StateOffset);
		AddType(builder, TypeOffset);
		AddNullMask(builder, NullMask);
		AddInstantActionsOnStateChange(builder, InstantActionsOnStateChange);
		AddDisabled(builder, Disabled);
		return EndIEntityStateComponent(builder);
	}

	public static void StartIEntityStateComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddType(FlatBufferBuilder builder, StringOffset typeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, typeOffset.Value, 0);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateOffset.Value, 0);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(2, disabled, false);
	}

	public static void AddStateChangeCondition(FlatBufferBuilder builder, Offset<IConditionGroup> stateChangeConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, stateChangeConditionOffset.Value, 0);
	}

	public static void AddStateChangeBehaviors(FlatBufferBuilder builder, VectorOffset stateChangeBehaviorsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, stateChangeBehaviorsOffset.Value, 0);
	}

	public static VectorOffset CreateStateChangeBehaviorsVector(FlatBufferBuilder builder, Offset<IStateChangeBehavior>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStateChangeBehaviorsVectorBlock(FlatBufferBuilder builder, Offset<IStateChangeBehavior>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IStateChangeBehavior>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateChangeBehaviorsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IStateChangeBehavior>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IStateChangeBehavior>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateChangeBehaviorsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IStateChangeBehavior>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStateChangeBehaviorsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddInstantActionsOnStateChange(FlatBufferBuilder builder, bool instantActionsOnStateChange)
	{
		builder.AddBool(5, instantActionsOnStateChange, false);
	}

	public static void AddLockConfig(FlatBufferBuilder builder, Offset<ILockConfig> lockConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, lockConfigOffset.Value, 0);
	}

	public static void AddStateConfigs(FlatBufferBuilder builder, VectorOffset stateConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, stateConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateStateConfigsVector(FlatBufferBuilder builder, Offset<IStateConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStateConfigsVectorBlock(FlatBufferBuilder builder, Offset<IStateConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IStateConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IStateConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IStateConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IStateConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStateConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCycleStates(FlatBufferBuilder builder, VectorOffset cycleStatesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, cycleStatesOffset.Value, 0);
	}

	public static VectorOffset CreateCycleStatesVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCycleStatesVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCycleStatesVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCycleStatesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCycleStatesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPrefabPerformanceType(FlatBufferBuilder builder, StringOffset prefabPerformanceTypeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, prefabPerformanceTypeOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(10, nullMask, (byte)0);
	}

	public static Offset<IEntityStateComponent> EndIEntityStateComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityStateComponent>(builder.EndTable());
	}

	public IEntityStateComponentT UnPack()
	{
		IEntityStateComponentT entityStateComponentT = new IEntityStateComponentT();
		UnPackTo(entityStateComponentT);
		return entityStateComponentT;
	}

	public void UnPackTo(IEntityStateComponentT _o)
	{
		_o.Type = Type;
		_o.State = State;
		_o.Disabled = Disabled;
		_o.StateChangeCondition = (StateChangeCondition.HasValue ? StateChangeCondition.Value.UnPack() : null);
		_o.StateChangeBehaviors = new List<IStateChangeBehaviorT>();
		for (int i = 0; i < StateChangeBehaviorsLength; i++)
		{
			_o.StateChangeBehaviors.Add(StateChangeBehaviors(i).HasValue ? StateChangeBehaviors(i).Value.UnPack() : null);
		}
		_o.InstantActionsOnStateChange = InstantActionsOnStateChange;
		_o.LockConfig = (LockConfig.HasValue ? LockConfig.Value.UnPack() : null);
		_o.StateConfigs = new List<IStateConfigT>();
		for (int j = 0; j < StateConfigsLength; j++)
		{
			_o.StateConfigs.Add(StateConfigs(j).HasValue ? StateConfigs(j).Value.UnPack() : null);
		}
		_o.CycleStates = new List<string>();
		for (int k = 0; k < CycleStatesLength; k++)
		{
			_o.CycleStates.Add(CycleStates(k));
		}
		_o.PrefabPerformanceType = PrefabPerformanceType;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityStateComponent> Pack(FlatBufferBuilder builder, IEntityStateComponentT _o)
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
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset typeOffset = ((_o.Type == null) ? default(StringOffset) : builder.CreateString(_o.Type));
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		Offset<IConditionGroup> stateChangeConditionOffset = ((_o.StateChangeCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.StateChangeCondition));
		VectorOffset stateChangeBehaviorsOffset = default;
		if (_o.StateChangeBehaviors != null)
		{
			Offset<IStateChangeBehavior>[] array = new Offset<IStateChangeBehavior>[_o.StateChangeBehaviors.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IStateChangeBehavior.Pack(builder, _o.StateChangeBehaviors[i]);
			}
			stateChangeBehaviorsOffset = CreateStateChangeBehaviorsVector(builder, array);
		}
		Offset<ILockConfig> lockConfigOffset = ((_o.LockConfig == null) ? default(Offset<ILockConfig>) : ILockConfig.Pack(builder, _o.LockConfig));
		VectorOffset stateConfigsOffset = default;
		if (_o.StateConfigs != null)
		{
			Offset<IStateConfig>[] array2 = new Offset<IStateConfig>[_o.StateConfigs.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IStateConfig.Pack(builder, _o.StateConfigs[j]);
			}
			stateConfigsOffset = CreateStateConfigsVector(builder, array2);
		}
		VectorOffset cycleStatesOffset = default;
		if (_o.CycleStates != null)
		{
			StringOffset[] array3 = new StringOffset[_o.CycleStates.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = builder.CreateString(_o.CycleStates[k]);
			}
			cycleStatesOffset = CreateCycleStatesVector(builder, array3);
		}
		StringOffset prefabPerformanceTypeOffset = ((_o.PrefabPerformanceType == null) ? default(StringOffset) : builder.CreateString(_o.PrefabPerformanceType));
		return CreateIEntityStateComponent(builder, typeOffset, stateOffset, _o.Disabled, stateChangeConditionOffset, stateChangeBehaviorsOffset, _o.InstantActionsOnStateChange, lockConfigOffset, stateConfigsOffset, cycleStatesOffset, prefabPerformanceTypeOffset, _o.NullMask);
	}
}
