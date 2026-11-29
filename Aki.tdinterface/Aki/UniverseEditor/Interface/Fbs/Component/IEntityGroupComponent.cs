using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityGroupComponent : IFlatbufferObject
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

	public int StateTriggersLength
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

	public IFinishStateTrigger? FinishState
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFinishStateTrigger).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IFailureStateTrigger? FailureState
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IFailureStateTrigger).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IEntityGroupComponent GetRootAsIEntityGroupComponent(ByteBuffer _bb)
	{
		return GetRootAsIEntityGroupComponent(_bb, default);
	}

	public static IEntityGroupComponent GetRootAsIEntityGroupComponent(ByteBuffer _bb, IEntityGroupComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityGroupComponent __assign(int _i, ByteBuffer _bb)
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

	public IEntityStateTrigger? StateTriggers(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityStateTrigger).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEntityGroupComponent> CreateIEntityGroupComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset EntityIdsOffset = default(VectorOffset), VectorOffset StateTriggersOffset = default(VectorOffset), Offset<IFinishStateTrigger> FinishStateOffset = default(Offset<IFinishStateTrigger>), Offset<IFailureStateTrigger> FailureStateOffset = default(Offset<IFailureStateTrigger>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddFailureState(builder, FailureStateOffset);
		AddFinishState(builder, FinishStateOffset);
		AddStateTriggers(builder, StateTriggersOffset);
		AddEntityIds(builder, EntityIdsOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIEntityGroupComponent(builder);
	}

	public static void StartIEntityGroupComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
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

	public static void AddStateTriggers(FlatBufferBuilder builder, VectorOffset stateTriggersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, stateTriggersOffset.Value, 0);
	}

	public static VectorOffset CreateStateTriggersVector(FlatBufferBuilder builder, Offset<IEntityStateTrigger>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStateTriggersVectorBlock(FlatBufferBuilder builder, Offset<IEntityStateTrigger>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityStateTrigger>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateTriggersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityStateTrigger>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityStateTrigger>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateTriggersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityStateTrigger>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStateTriggersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFinishState(FlatBufferBuilder builder, Offset<IFinishStateTrigger> finishStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, finishStateOffset.Value, 0);
	}

	public static void AddFailureState(FlatBufferBuilder builder, Offset<IFailureStateTrigger> failureStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, failureStateOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IEntityGroupComponent> EndIEntityGroupComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityGroupComponent>(builder.EndTable());
	}

	public IEntityGroupComponentT UnPack()
	{
		IEntityGroupComponentT entityGroupComponentT = new IEntityGroupComponentT();
		UnPackTo(entityGroupComponentT);
		return entityGroupComponentT;
	}

	public void UnPackTo(IEntityGroupComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.EntityIds = new List<int>();
		for (int i = 0; i < EntityIdsLength; i++)
		{
			_o.EntityIds.Add(EntityIds(i));
		}
		_o.StateTriggers = new List<IEntityStateTriggerT>();
		for (int j = 0; j < StateTriggersLength; j++)
		{
			_o.StateTriggers.Add(StateTriggers(j).HasValue ? StateTriggers(j).Value.UnPack() : null);
		}
		_o.FinishState = (FinishState.HasValue ? FinishState.Value.UnPack() : null);
		_o.FailureState = (FailureState.HasValue ? FailureState.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityGroupComponent> Pack(FlatBufferBuilder builder, IEntityGroupComponentT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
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
		VectorOffset stateTriggersOffset = default;
		if (_o.StateTriggers != null)
		{
			Offset<IEntityStateTrigger>[] array = new Offset<IEntityStateTrigger>[_o.StateTriggers.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityStateTrigger.Pack(builder, _o.StateTriggers[i]);
			}
			stateTriggersOffset = CreateStateTriggersVector(builder, array);
		}
		Offset<IFinishStateTrigger> finishStateOffset = ((_o.FinishState == null) ? default(Offset<IFinishStateTrigger>) : IFinishStateTrigger.Pack(builder, _o.FinishState));
		Offset<IFailureStateTrigger> failureStateOffset = ((_o.FailureState == null) ? default(Offset<IFailureStateTrigger>) : IFailureStateTrigger.Pack(builder, _o.FailureState));
		return CreateIEntityGroupComponent(builder, _o.Disabled, entityIdsOffset, stateTriggersOffset, finishStateOffset, failureStateOffset, _o.NullMask);
	}
}
