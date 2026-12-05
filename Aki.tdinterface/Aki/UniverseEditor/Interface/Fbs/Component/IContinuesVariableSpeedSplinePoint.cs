using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IContinuesVariableSpeedSplinePoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? Position
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? ArriveTangent
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? LeaveTangent
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ESplineLine LineType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ESplineLine.Linear;
			}
			return (ESplineLine)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Rotation
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITimePathConfig? IntervalTimePathConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ITimePathConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ConditionActionsLength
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

	public float KeepSpeed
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IContinuesVariableSpeedSplinePoint GetRootAsIContinuesVariableSpeedSplinePoint(ByteBuffer _bb)
	{
		return GetRootAsIContinuesVariableSpeedSplinePoint(_bb, default);
	}

	public static IContinuesVariableSpeedSplinePoint GetRootAsIContinuesVariableSpeedSplinePoint(ByteBuffer _bb, IContinuesVariableSpeedSplinePoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IContinuesVariableSpeedSplinePoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IConditionAction? ConditionActions(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionAction).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IContinuesVariableSpeedSplinePoint> CreateIContinuesVariableSpeedSplinePoint(FlatBufferBuilder builder, Offset<IVectorInfo> PositionOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> ArriveTangentOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> LeaveTangentOffset = default(Offset<IVectorInfo>), ESplineLine LineType = ESplineLine.Linear, Offset<IVectorInfo> RotationOffset = default(Offset<IVectorInfo>), Offset<ITimePathConfig> IntervalTimePathConfigOffset = default(Offset<ITimePathConfig>), VectorOffset ConditionActionsOffset = default(VectorOffset), float KeepSpeed = 0f, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddKeepSpeed(builder, KeepSpeed);
		AddConditionActions(builder, ConditionActionsOffset);
		AddIntervalTimePathConfig(builder, IntervalTimePathConfigOffset);
		AddRotation(builder, RotationOffset);
		AddLeaveTangent(builder, LeaveTangentOffset);
		AddArriveTangent(builder, ArriveTangentOffset);
		AddPosition(builder, PositionOffset);
		AddNullMask(builder, NullMask);
		AddLineType(builder, LineType);
		return EndIContinuesVariableSpeedSplinePoint(builder);
	}

	public static void StartIContinuesVariableSpeedSplinePoint(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVectorInfo> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, positionOffset.Value, 0);
	}

	public static void AddArriveTangent(FlatBufferBuilder builder, Offset<IVectorInfo> arriveTangentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, arriveTangentOffset.Value, 0);
	}

	public static void AddLeaveTangent(FlatBufferBuilder builder, Offset<IVectorInfo> leaveTangentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, leaveTangentOffset.Value, 0);
	}

	public static void AddLineType(FlatBufferBuilder builder, ESplineLine lineType)
	{
		builder.AddByte(3, (byte)lineType, (byte)0);
	}

	public static void AddRotation(FlatBufferBuilder builder, Offset<IVectorInfo> rotationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, rotationOffset.Value, 0);
	}

	public static void AddIntervalTimePathConfig(FlatBufferBuilder builder, Offset<ITimePathConfig> intervalTimePathConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, intervalTimePathConfigOffset.Value, 0);
	}

	public static void AddConditionActions(FlatBufferBuilder builder, VectorOffset conditionActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, conditionActionsOffset.Value, 0);
	}

	public static VectorOffset CreateConditionActionsVector(FlatBufferBuilder builder, Offset<IConditionAction>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionActionsVectorBlock(FlatBufferBuilder builder, Offset<IConditionAction>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionAction>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionAction>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddKeepSpeed(FlatBufferBuilder builder, float keepSpeed)
	{
		builder.AddFloat(7, keepSpeed, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IContinuesVariableSpeedSplinePoint> EndIContinuesVariableSpeedSplinePoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IContinuesVariableSpeedSplinePoint>(builder.EndTable());
	}

	public IContinuesVariableSpeedSplinePointT UnPack()
	{
		IContinuesVariableSpeedSplinePointT continuesVariableSpeedSplinePointT = new IContinuesVariableSpeedSplinePointT();
		UnPackTo(continuesVariableSpeedSplinePointT);
		return continuesVariableSpeedSplinePointT;
	}

	public void UnPackTo(IContinuesVariableSpeedSplinePointT _o)
	{
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.ArriveTangent = (ArriveTangent.HasValue ? ArriveTangent.Value.UnPack() : null);
		_o.LeaveTangent = (LeaveTangent.HasValue ? LeaveTangent.Value.UnPack() : null);
		_o.LineType = LineType;
		_o.Rotation = (Rotation.HasValue ? Rotation.Value.UnPack() : null);
		_o.IntervalTimePathConfig = (IntervalTimePathConfig.HasValue ? IntervalTimePathConfig.Value.UnPack() : null);
		_o.ConditionActions = new List<IConditionActionT>();
		for (int i = 0; i < ConditionActionsLength; i++)
		{
			_o.ConditionActions.Add(ConditionActions(i).HasValue ? ConditionActions(i).Value.UnPack() : null);
		}
		_o.KeepSpeed = KeepSpeed;
		_o.NullMask = NullMask;
	}

	public static Offset<IContinuesVariableSpeedSplinePoint> Pack(FlatBufferBuilder builder, IContinuesVariableSpeedSplinePointT _o)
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
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> positionOffset = ((_o.Position == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Position));
		Offset<IVectorInfo> arriveTangentOffset = ((_o.ArriveTangent == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.ArriveTangent));
		Offset<IVectorInfo> leaveTangentOffset = ((_o.LeaveTangent == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.LeaveTangent));
		Offset<IVectorInfo> rotationOffset = ((_o.Rotation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rotation));
		Offset<ITimePathConfig> intervalTimePathConfigOffset = ((_o.IntervalTimePathConfig == null) ? default(Offset<ITimePathConfig>) : ITimePathConfig.Pack(builder, _o.IntervalTimePathConfig));
		VectorOffset conditionActionsOffset = default;
		if (_o.ConditionActions != null)
		{
			Offset<IConditionAction>[] array = new Offset<IConditionAction>[_o.ConditionActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IConditionAction.Pack(builder, _o.ConditionActions[i]);
			}
			conditionActionsOffset = CreateConditionActionsVector(builder, array);
		}
		return CreateIContinuesVariableSpeedSplinePoint(builder, positionOffset, arriveTangentOffset, leaveTangentOffset, _o.LineType, rotationOffset, intervalTimePathConfigOffset, conditionActionsOffset, _o.KeepSpeed, _o.NullMask);
	}
}
