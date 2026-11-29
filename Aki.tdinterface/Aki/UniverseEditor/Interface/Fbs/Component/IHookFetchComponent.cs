using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHookFetchComponent : IFlatbufferObject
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

	public ISphereTriggerShape? Range
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISphereTriggerShape).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool UseRangeComponent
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

	public IHookFetchMoveUniform? MoveMode
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IHookFetchMoveUniform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConditionGroup? HookEnableCondition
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

	public int HookActionsLength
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

	public int FinishActionsLength
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IHookFetchComponent GetRootAsIHookFetchComponent(ByteBuffer _bb)
	{
		return GetRootAsIHookFetchComponent(_bb, default);
	}

	public static IHookFetchComponent GetRootAsIHookFetchComponent(ByteBuffer _bb, IHookFetchComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHookFetchComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? HookActions(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? FinishActions(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IHookFetchComponent> CreateIHookFetchComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<ISphereTriggerShape> RangeOffset = default(Offset<ISphereTriggerShape>), bool UseRangeComponent = false, Offset<IHookFetchMoveUniform> MoveModeOffset = default(Offset<IHookFetchMoveUniform>), Offset<IConditionGroup> HookEnableConditionOffset = default(Offset<IConditionGroup>), VectorOffset HookActionsOffset = default(VectorOffset), VectorOffset FinishActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddFinishActions(builder, FinishActionsOffset);
		AddHookActions(builder, HookActionsOffset);
		AddHookEnableCondition(builder, HookEnableConditionOffset);
		AddMoveMode(builder, MoveModeOffset);
		AddRange(builder, RangeOffset);
		AddNullMask(builder, NullMask);
		AddUseRangeComponent(builder, UseRangeComponent);
		AddDisabled(builder, Disabled);
		return EndIHookFetchComponent(builder);
	}

	public static void StartIHookFetchComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddRange(FlatBufferBuilder builder, Offset<ISphereTriggerShape> rangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rangeOffset.Value, 0);
	}

	public static void AddUseRangeComponent(FlatBufferBuilder builder, bool useRangeComponent)
	{
		builder.AddBool(2, useRangeComponent, false);
	}

	public static void AddMoveMode(FlatBufferBuilder builder, Offset<IHookFetchMoveUniform> moveModeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, moveModeOffset.Value, 0);
	}

	public static void AddHookEnableCondition(FlatBufferBuilder builder, Offset<IConditionGroup> hookEnableConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, hookEnableConditionOffset.Value, 0);
	}

	public static void AddHookActions(FlatBufferBuilder builder, VectorOffset hookActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, hookActionsOffset.Value, 0);
	}

	public static VectorOffset CreateHookActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHookActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHookActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHookActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHookActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFinishActions(FlatBufferBuilder builder, VectorOffset finishActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, finishActionsOffset.Value, 0);
	}

	public static VectorOffset CreateFinishActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFinishActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IHookFetchComponent> EndIHookFetchComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHookFetchComponent>(builder.EndTable());
	}

	public IHookFetchComponentT UnPack()
	{
		IHookFetchComponentT hookFetchComponentT = new IHookFetchComponentT();
		UnPackTo(hookFetchComponentT);
		return hookFetchComponentT;
	}

	public void UnPackTo(IHookFetchComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Range = (Range.HasValue ? Range.Value.UnPack() : null);
		_o.UseRangeComponent = UseRangeComponent;
		_o.MoveMode = (MoveMode.HasValue ? MoveMode.Value.UnPack() : null);
		_o.HookEnableCondition = (HookEnableCondition.HasValue ? HookEnableCondition.Value.UnPack() : null);
		_o.HookActions = new List<IActionInfoT>();
		for (int i = 0; i < HookActionsLength; i++)
		{
			_o.HookActions.Add(HookActions(i).HasValue ? HookActions(i).Value.UnPack() : null);
		}
		_o.FinishActions = new List<IActionInfoT>();
		for (int j = 0; j < FinishActionsLength; j++)
		{
			_o.FinishActions.Add(FinishActions(j).HasValue ? FinishActions(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IHookFetchComponent> Pack(FlatBufferBuilder builder, IHookFetchComponentT _o)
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
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISphereTriggerShape> rangeOffset = ((_o.Range == null) ? default(Offset<ISphereTriggerShape>) : ISphereTriggerShape.Pack(builder, _o.Range));
		Offset<IHookFetchMoveUniform> moveModeOffset = ((_o.MoveMode == null) ? default(Offset<IHookFetchMoveUniform>) : IHookFetchMoveUniform.Pack(builder, _o.MoveMode));
		Offset<IConditionGroup> hookEnableConditionOffset = ((_o.HookEnableCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.HookEnableCondition));
		VectorOffset hookActionsOffset = default;
		if (_o.HookActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.HookActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.HookActions[i]);
			}
			hookActionsOffset = CreateHookActionsVector(builder, array);
		}
		VectorOffset finishActionsOffset = default;
		if (_o.FinishActions != null)
		{
			Offset<IActionInfo>[] array2 = new Offset<IActionInfo>[_o.FinishActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IActionInfo.Pack(builder, _o.FinishActions[j]);
			}
			finishActionsOffset = CreateFinishActionsVector(builder, array2);
		}
		return CreateIHookFetchComponent(builder, _o.Disabled, rangeOffset, _o.UseRangeComponent, moveModeOffset, hookEnableConditionOffset, hookActionsOffset, finishActionsOffset, _o.NullMask);
	}
}
