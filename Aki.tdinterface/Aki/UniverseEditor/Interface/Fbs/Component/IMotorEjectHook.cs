using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMotorEjectHook : IFlatbufferObject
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

	public float MinPitchAngle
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

	public float DefaultPitchAngle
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

	public float MaxPitchAngle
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

	public float MaxYawAngleDelta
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

	public float MaxEjectDistance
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

	public float InterpSpeed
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

	public TMotorAutoEjectConfig AutoEjectConfigType
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return TMotorAutoEjectConfig.NONE;
			}
			return (TMotorAutoEjectConfig)__p.bb.Get(num + __p.bb_pos);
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

	public static IMotorEjectHook GetRootAsIMotorEjectHook(ByteBuffer _bb)
	{
		return GetRootAsIMotorEjectHook(_bb, default);
	}

	public static IMotorEjectHook GetRootAsIMotorEjectHook(ByteBuffer _bb, IMotorEjectHook obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorEjectHook __assign(int _i, ByteBuffer _bb)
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

	public TTable? AutoEjectConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMotorAutoEjectNextHookConfig AutoEjectConfigAsIMotorAutoEjectNextHookConfig()
	{
		return this.AutoEjectConfig<IMotorAutoEjectNextHookConfig>().Value;
	}

	public IMotorAutoEjectPositionEntityConfig AutoEjectConfigAsIMotorAutoEjectPositionEntityConfig()
	{
		return this.AutoEjectConfig<IMotorAutoEjectPositionEntityConfig>().Value;
	}

	public static Offset<IMotorEjectHook> CreateIMotorEjectHook(FlatBufferBuilder builder, EHookInteractType Type = EHookInteractType.FixedPointHook, VectorOffset HookActionsOffset = default(VectorOffset), VectorOffset ExitHookActionsOffset = default(VectorOffset), VectorOffset FinishActionsOffset = default(VectorOffset), Offset<IClientHookActionConfig> ClientHookActionConfigOffset = default(Offset<IClientHookActionConfig>), float MinPitchAngle = 0f, float DefaultPitchAngle = 0f, float MaxPitchAngle = 0f, float MaxYawAngleDelta = 0f, float MaxEjectDistance = 0f, float InterpSpeed = 0f, TMotorAutoEjectConfig AutoEjectConfig_type = TMotorAutoEjectConfig.NONE, int AutoEjectConfigOffset = 0, byte NullMask = 0)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(14);
		AddAutoEjectConfig(builder, AutoEjectConfigOffset);
		AddInterpSpeed(builder, InterpSpeed);
		AddMaxEjectDistance(builder, MaxEjectDistance);
		AddMaxYawAngleDelta(builder, MaxYawAngleDelta);
		AddMaxPitchAngle(builder, MaxPitchAngle);
		AddDefaultPitchAngle(builder, DefaultPitchAngle);
		AddMinPitchAngle(builder, MinPitchAngle);
		AddClientHookActionConfig(builder, ClientHookActionConfigOffset);
		AddFinishActions(builder, FinishActionsOffset);
		AddExitHookActions(builder, ExitHookActionsOffset);
		AddHookActions(builder, HookActionsOffset);
		AddNullMask(builder, NullMask);
		AddAutoEjectConfigType(builder, AutoEjectConfig_type);
		AddType(builder, Type);
		return EndIMotorEjectHook(builder);
	}

	public static void StartIMotorEjectHook(FlatBufferBuilder builder)
	{
		builder.StartTable(14);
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

	public static void AddMinPitchAngle(FlatBufferBuilder builder, float minPitchAngle)
	{
		builder.AddFloat(5, minPitchAngle, 0.0);
	}

	public static void AddDefaultPitchAngle(FlatBufferBuilder builder, float defaultPitchAngle)
	{
		builder.AddFloat(6, defaultPitchAngle, 0.0);
	}

	public static void AddMaxPitchAngle(FlatBufferBuilder builder, float maxPitchAngle)
	{
		builder.AddFloat(7, maxPitchAngle, 0.0);
	}

	public static void AddMaxYawAngleDelta(FlatBufferBuilder builder, float maxYawAngleDelta)
	{
		builder.AddFloat(8, maxYawAngleDelta, 0.0);
	}

	public static void AddMaxEjectDistance(FlatBufferBuilder builder, float maxEjectDistance)
	{
		builder.AddFloat(9, maxEjectDistance, 0.0);
	}

	public static void AddInterpSpeed(FlatBufferBuilder builder, float interpSpeed)
	{
		builder.AddFloat(10, interpSpeed, 0.0);
	}

	public static void AddAutoEjectConfigType(FlatBufferBuilder builder, TMotorAutoEjectConfig autoEjectConfigType)
	{
		builder.AddByte(11, (byte)autoEjectConfigType, (byte)0);
	}

	public static void AddAutoEjectConfig(FlatBufferBuilder builder, int autoEjectConfigOffset)
	{
		builder.AddOffset(12, autoEjectConfigOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(13, nullMask, (byte)0);
	}

	public static Offset<IMotorEjectHook> EndIMotorEjectHook(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorEjectHook>(builder.EndTable());
	}

	public IMotorEjectHookT UnPack()
	{
		IMotorEjectHookT motorEjectHookT = new IMotorEjectHookT();
		UnPackTo(motorEjectHookT);
		return motorEjectHookT;
	}

	public void UnPackTo(IMotorEjectHookT _o)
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
		_o.MinPitchAngle = MinPitchAngle;
		_o.DefaultPitchAngle = DefaultPitchAngle;
		_o.MaxPitchAngle = MaxPitchAngle;
		_o.MaxYawAngleDelta = MaxYawAngleDelta;
		_o.MaxEjectDistance = MaxEjectDistance;
		_o.InterpSpeed = InterpSpeed;
		_o.AutoEjectConfig = new TMotorAutoEjectConfigUnion();
		_o.AutoEjectConfig.Type = AutoEjectConfigType;
		switch (AutoEjectConfigType)
		{
		case TMotorAutoEjectConfig.IMotorAutoEjectNextHookConfig:
			_o.AutoEjectConfig.Value = (this.AutoEjectConfig<IMotorAutoEjectNextHookConfig>().HasValue ? this.AutoEjectConfig<IMotorAutoEjectNextHookConfig>().Value.UnPack() : null);
			break;
		case TMotorAutoEjectConfig.IMotorAutoEjectPositionEntityConfig:
			_o.AutoEjectConfig.Value = (this.AutoEjectConfig<IMotorAutoEjectPositionEntityConfig>().HasValue ? this.AutoEjectConfig<IMotorAutoEjectPositionEntityConfig>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IMotorEjectHook> Pack(FlatBufferBuilder builder, IMotorEjectHookT _o)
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
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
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
		TMotorAutoEjectConfig autoEjectConfig_type = ((_o.AutoEjectConfig != null) ? _o.AutoEjectConfig.Type : TMotorAutoEjectConfig.NONE);
		int autoEjectConfigOffset = ((_o.AutoEjectConfig != null) ? TMotorAutoEjectConfigUnion.Pack(builder, _o.AutoEjectConfig) : 0);
		return CreateIMotorEjectHook(builder, _o.Type, hookActionsOffset, exitHookActionsOffset, finishActionsOffset, clientHookActionConfigOffset, _o.MinPitchAngle, _o.DefaultPitchAngle, _o.MaxPitchAngle, _o.MaxYawAngleDelta, _o.MaxEjectDistance, _o.InterpSpeed, autoEjectConfig_type, autoEjectConfigOffset, _o.NullMask);
	}
}
