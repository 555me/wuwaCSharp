using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPilotThrow : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHookInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHookInteractType.FixedPointHook;
			}
			return (EHookInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int HookActionsLength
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

	public int ExitHookActionsLength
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

	public int FinishActionsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IClientHookActionConfig? ClientHookActionConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IClientHookActionConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int TitanEntityId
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

	public float MinPitchAngle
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

	public float DefaultPitchAngle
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

	public float MaxPitchAngle
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxYawAngleDelta
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float FlySpeed
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Gravity
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int TargetListLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public EPilotThrowAutoThrowType AutoThrowType
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return EPilotThrowAutoThrowType.LowAngle;
			}
			return (EPilotThrowAutoThrowType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsAutoRide
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableInterrupt
	{
		get
		{
			int num = __p.__offset(34);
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
			int num = __p.__offset(36);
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

	public static IPilotThrow GetRootAsIPilotThrow(ByteBuffer _bb)
	{
		return GetRootAsIPilotThrow(_bb, default);
	}

	public static IPilotThrow GetRootAsIPilotThrow(ByteBuffer _bb, IPilotThrow obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPilotThrow __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? HookActions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? ExitHookActions(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? FinishActions(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IPilotThrowTarget? TargetList(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(IPilotThrowTarget).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPilotThrow> CreateIPilotThrow(FlatBufferBuilder builder, EHookInteractType Type = EHookInteractType.FixedPointHook, VectorOffset HookActionsOffset = default(VectorOffset), VectorOffset ExitHookActionsOffset = default(VectorOffset), VectorOffset FinishActionsOffset = default(VectorOffset), Offset<IClientHookActionConfig> ClientHookActionConfigOffset = default(Offset<IClientHookActionConfig>), int TitanEntityId = 0, float MinPitchAngle = 0f, float DefaultPitchAngle = 0f, float MaxPitchAngle = 0f, float MaxYawAngleDelta = 0f, float FlySpeed = 0f, float Gravity = 0f, VectorOffset TargetListOffset = default(VectorOffset), EPilotThrowAutoThrowType AutoThrowType = EPilotThrowAutoThrowType.LowAngle, bool IsAutoRide = false, bool DisableInterrupt = false, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(17);
		AddTargetList(builder, TargetListOffset);
		AddGravity(builder, Gravity);
		AddFlySpeed(builder, FlySpeed);
		AddMaxYawAngleDelta(builder, MaxYawAngleDelta);
		AddMaxPitchAngle(builder, MaxPitchAngle);
		AddDefaultPitchAngle(builder, DefaultPitchAngle);
		AddMinPitchAngle(builder, MinPitchAngle);
		AddTitanEntityId(builder, TitanEntityId);
		AddClientHookActionConfig(builder, ClientHookActionConfigOffset);
		AddFinishActions(builder, FinishActionsOffset);
		AddExitHookActions(builder, ExitHookActionsOffset);
		AddHookActions(builder, HookActionsOffset);
		AddNullMask(builder, NullMask);
		AddDisableInterrupt(builder, DisableInterrupt);
		AddIsAutoRide(builder, IsAutoRide);
		AddAutoThrowType(builder, AutoThrowType);
		AddType(builder, Type);
		return EndIPilotThrow(builder);
	}

	public static void StartIPilotThrow(FlatBufferBuilder builder)
	{
		builder.StartTable(17);
	}

	public static void AddType(FlatBufferBuilder builder, EHookInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHookActions(FlatBufferBuilder builder, VectorOffset hookActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, hookActionsOffset.Value, 0);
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

	public static void AddExitHookActions(FlatBufferBuilder builder, VectorOffset exitHookActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, exitHookActionsOffset.Value, 0);
	}

	public static VectorOffset CreateExitHookActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExitHookActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExitHookActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExitHookActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExitHookActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFinishActions(FlatBufferBuilder builder, VectorOffset finishActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, finishActionsOffset.Value, 0);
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

	public static void AddClientHookActionConfig(FlatBufferBuilder builder, Offset<IClientHookActionConfig> clientHookActionConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, clientHookActionConfigOffset.Value, 0);
	}

	public static void AddTitanEntityId(FlatBufferBuilder builder, int titanEntityId)
	{
		builder.AddInt(5, titanEntityId, 0);
	}

	public static void AddMinPitchAngle(FlatBufferBuilder builder, float minPitchAngle)
	{
		builder.AddFloat(6, minPitchAngle, 0.0);
	}

	public static void AddDefaultPitchAngle(FlatBufferBuilder builder, float defaultPitchAngle)
	{
		builder.AddFloat(7, defaultPitchAngle, 0.0);
	}

	public static void AddMaxPitchAngle(FlatBufferBuilder builder, float maxPitchAngle)
	{
		builder.AddFloat(8, maxPitchAngle, 0.0);
	}

	public static void AddMaxYawAngleDelta(FlatBufferBuilder builder, float maxYawAngleDelta)
	{
		builder.AddFloat(9, maxYawAngleDelta, 0.0);
	}

	public static void AddFlySpeed(FlatBufferBuilder builder, float flySpeed)
	{
		builder.AddFloat(10, flySpeed, 0.0);
	}

	public static void AddGravity(FlatBufferBuilder builder, float gravity)
	{
		builder.AddFloat(11, gravity, 0.0);
	}

	public static void AddTargetList(FlatBufferBuilder builder, VectorOffset targetListOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, targetListOffset.Value, 0);
	}

	public static VectorOffset CreateTargetListVector(FlatBufferBuilder builder, Offset<IPilotThrowTarget>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetListVectorBlock(FlatBufferBuilder builder, Offset<IPilotThrowTarget>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPilotThrowTarget>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPilotThrowTarget>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPilotThrowTarget>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPilotThrowTarget>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTargetListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAutoThrowType(FlatBufferBuilder builder, EPilotThrowAutoThrowType autoThrowType)
	{
		builder.AddByte(13, (byte)autoThrowType, (byte)0);
	}

	public static void AddIsAutoRide(FlatBufferBuilder builder, bool isAutoRide)
	{
		builder.AddBool(14, isAutoRide, false);
	}

	public static void AddDisableInterrupt(FlatBufferBuilder builder, bool disableInterrupt)
	{
		builder.AddBool(15, disableInterrupt, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(16, nullMask, (byte)0);
	}

	public static Offset<IPilotThrow> EndIPilotThrow(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPilotThrow>(builder.EndTable());
	}

	public IPilotThrowT UnPack()
	{
		IPilotThrowT pilotThrowT = new IPilotThrowT();
		UnPackTo(pilotThrowT);
		return pilotThrowT;
	}

	public void UnPackTo(IPilotThrowT _o)
	{
		_o.Type = Type;
		_o.HookActions = new List<IActionInfoT>();
		for (int i = 0; i < HookActionsLength; i++)
		{
			_o.HookActions.Add(HookActions(i).HasValue ? HookActions(i).Value.UnPack() : null);
		}
		_o.ExitHookActions = new List<IActionInfoT>();
		for (int j = 0; j < ExitHookActionsLength; j++)
		{
			_o.ExitHookActions.Add(ExitHookActions(j).HasValue ? ExitHookActions(j).Value.UnPack() : null);
		}
		_o.FinishActions = new List<IActionInfoT>();
		for (int k = 0; k < FinishActionsLength; k++)
		{
			_o.FinishActions.Add(FinishActions(k).HasValue ? FinishActions(k).Value.UnPack() : null);
		}
		_o.ClientHookActionConfig = (ClientHookActionConfig.HasValue ? ClientHookActionConfig.Value.UnPack() : null);
		_o.TitanEntityId = TitanEntityId;
		_o.MinPitchAngle = MinPitchAngle;
		_o.DefaultPitchAngle = DefaultPitchAngle;
		_o.MaxPitchAngle = MaxPitchAngle;
		_o.MaxYawAngleDelta = MaxYawAngleDelta;
		_o.FlySpeed = FlySpeed;
		_o.Gravity = Gravity;
		_o.TargetList = new List<IPilotThrowTargetT>();
		for (int l = 0; l < TargetListLength; l++)
		{
			_o.TargetList.Add(TargetList(l).HasValue ? TargetList(l).Value.UnPack() : null);
		}
		_o.AutoThrowType = AutoThrowType;
		_o.IsAutoRide = IsAutoRide;
		_o.DisableInterrupt = DisableInterrupt;
		_o.NullMask = NullMask;
	}

	public static Offset<IPilotThrow> Pack(FlatBufferBuilder builder, IPilotThrowT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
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
		VectorOffset exitHookActionsOffset = default;
		if (_o.ExitHookActions != null)
		{
			Offset<IActionInfo>[] array2 = new Offset<IActionInfo>[_o.ExitHookActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IActionInfo.Pack(builder, _o.ExitHookActions[j]);
			}
			exitHookActionsOffset = CreateExitHookActionsVector(builder, array2);
		}
		VectorOffset finishActionsOffset = default;
		if (_o.FinishActions != null)
		{
			Offset<IActionInfo>[] array3 = new Offset<IActionInfo>[_o.FinishActions.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IActionInfo.Pack(builder, _o.FinishActions[k]);
			}
			finishActionsOffset = CreateFinishActionsVector(builder, array3);
		}
		Offset<IClientHookActionConfig> clientHookActionConfigOffset = ((_o.ClientHookActionConfig == null) ? default(Offset<IClientHookActionConfig>) : IClientHookActionConfig.Pack(builder, _o.ClientHookActionConfig));
		VectorOffset targetListOffset = default;
		if (_o.TargetList != null)
		{
			Offset<IPilotThrowTarget>[] array4 = new Offset<IPilotThrowTarget>[_o.TargetList.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = IPilotThrowTarget.Pack(builder, _o.TargetList[l]);
			}
			targetListOffset = CreateTargetListVector(builder, array4);
		}
		return CreateIPilotThrow(builder, _o.Type, hookActionsOffset, exitHookActionsOffset, finishActionsOffset, clientHookActionConfigOffset, _o.TitanEntityId, _o.MinPitchAngle, _o.DefaultPitchAngle, _o.MaxPitchAngle, _o.MaxYawAngleDelta, _o.FlySpeed, _o.Gravity, targetListOffset, _o.AutoThrowType, _o.IsAutoRide, _o.DisableInterrupt, _o.NullMask);
	}
}
