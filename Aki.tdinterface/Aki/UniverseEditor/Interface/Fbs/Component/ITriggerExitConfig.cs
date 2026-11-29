using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITriggerExitConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ExtraRange
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxTriggerTimes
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

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int MatchTypeCount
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

	public bool ExitByNotEnterCondition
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

	public int ActionsLength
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

	public bool DisableExecuteActionsWhenDestroy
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static ITriggerExitConfig GetRootAsITriggerExitConfig(ByteBuffer _bb)
	{
		return GetRootAsITriggerExitConfig(_bb, default);
	}

	public static ITriggerExitConfig GetRootAsITriggerExitConfig(ByteBuffer _bb, ITriggerExitConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerExitConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? Actions(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ITriggerExitConfig> CreateITriggerExitConfig(FlatBufferBuilder builder, int ExtraRange = 0, int MaxTriggerTimes = 0, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), int MatchTypeCount = 0, bool ExitByNotEnterCondition = false, VectorOffset ActionsOffset = default(VectorOffset), bool DisableExecuteActionsWhenDestroy = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddActions(builder, ActionsOffset);
		AddMatchTypeCount(builder, MatchTypeCount);
		AddCondition(builder, ConditionOffset);
		AddMaxTriggerTimes(builder, MaxTriggerTimes);
		AddExtraRange(builder, ExtraRange);
		AddNullMask(builder, NullMask);
		AddDisableExecuteActionsWhenDestroy(builder, DisableExecuteActionsWhenDestroy);
		AddExitByNotEnterCondition(builder, ExitByNotEnterCondition);
		return EndITriggerExitConfig(builder);
	}

	public static void StartITriggerExitConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddExtraRange(FlatBufferBuilder builder, int extraRange)
	{
		builder.AddInt(0, extraRange, 0);
	}

	public static void AddMaxTriggerTimes(FlatBufferBuilder builder, int maxTriggerTimes)
	{
		builder.AddInt(1, maxTriggerTimes, 0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, conditionOffset.Value, 0);
	}

	public static void AddMatchTypeCount(FlatBufferBuilder builder, int matchTypeCount)
	{
		builder.AddInt(3, matchTypeCount, 0);
	}

	public static void AddExitByNotEnterCondition(FlatBufferBuilder builder, bool exitByNotEnterCondition)
	{
		builder.AddBool(4, exitByNotEnterCondition, false);
	}

	public static void AddActions(FlatBufferBuilder builder, VectorOffset actionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, actionsOffset.Value, 0);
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

	public static void AddDisableExecuteActionsWhenDestroy(FlatBufferBuilder builder, bool disableExecuteActionsWhenDestroy)
	{
		builder.AddBool(6, disableExecuteActionsWhenDestroy, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<ITriggerExitConfig> EndITriggerExitConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITriggerExitConfig>(builder.EndTable());
	}

	public ITriggerExitConfigT UnPack()
	{
		ITriggerExitConfigT triggerExitConfigT = new ITriggerExitConfigT();
		UnPackTo(triggerExitConfigT);
		return triggerExitConfigT;
	}

	public void UnPackTo(ITriggerExitConfigT _o)
	{
		_o.ExtraRange = ExtraRange;
		_o.MaxTriggerTimes = MaxTriggerTimes;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.MatchTypeCount = MatchTypeCount;
		_o.ExitByNotEnterCondition = ExitByNotEnterCondition;
		_o.Actions = new List<IActionInfoT>();
		for (int i = 0; i < ActionsLength; i++)
		{
			_o.Actions.Add(Actions(i).HasValue ? Actions(i).Value.UnPack() : null);
		}
		_o.DisableExecuteActionsWhenDestroy = DisableExecuteActionsWhenDestroy;
		_o.NullMask = NullMask;
	}

	public static Offset<ITriggerExitConfig> Pack(FlatBufferBuilder builder, ITriggerExitConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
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
		return CreateITriggerExitConfig(builder, _o.ExtraRange, _o.MaxTriggerTimes, conditionOffset, _o.MatchTypeCount, _o.ExitByNotEnterCondition, actionsOffset, _o.DisableExecuteActionsWhenDestroy, _o.NullMask);
	}
}
