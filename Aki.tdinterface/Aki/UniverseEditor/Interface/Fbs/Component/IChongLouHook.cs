using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IChongLouHook : IFlatbufferObject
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

	public float HookMoveSpeed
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

	public float Acceleration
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

	public float LateralMoveSpeed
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

	public float LateralAccelerateTime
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

	public float LateralDecelerateTime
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

	public float MaxLateralOffset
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

	public float VerticalMoveSpeed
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

	public float VerticalAccelerateTime
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float VerticalDecelerateTime
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChongLouHook GetRootAsIChongLouHook(ByteBuffer _bb)
	{
		return GetRootAsIChongLouHook(_bb, default);
	}

	public static IChongLouHook GetRootAsIChongLouHook(ByteBuffer _bb, IChongLouHook obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChongLouHook __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IChongLouHook> CreateIChongLouHook(FlatBufferBuilder builder, EHookInteractType Type = EHookInteractType.FixedPointHook, VectorOffset HookActionsOffset = default(VectorOffset), VectorOffset ExitHookActionsOffset = default(VectorOffset), VectorOffset FinishActionsOffset = default(VectorOffset), Offset<IClientHookActionConfig> ClientHookActionConfigOffset = default(Offset<IClientHookActionConfig>), float HookMoveSpeed = 0f, float Acceleration = 0f, float LateralMoveSpeed = 0f, float LateralAccelerateTime = 0f, float LateralDecelerateTime = 0f, float MaxLateralOffset = 0f, float VerticalMoveSpeed = 0f, float VerticalAccelerateTime = 0f, float VerticalDecelerateTime = 0f, ushort NullMask = 0)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(15);
		AddVerticalDecelerateTime(builder, VerticalDecelerateTime);
		AddVerticalAccelerateTime(builder, VerticalAccelerateTime);
		AddVerticalMoveSpeed(builder, VerticalMoveSpeed);
		AddMaxLateralOffset(builder, MaxLateralOffset);
		AddLateralDecelerateTime(builder, LateralDecelerateTime);
		AddLateralAccelerateTime(builder, LateralAccelerateTime);
		AddLateralMoveSpeed(builder, LateralMoveSpeed);
		AddAcceleration(builder, Acceleration);
		AddHookMoveSpeed(builder, HookMoveSpeed);
		AddClientHookActionConfig(builder, ClientHookActionConfigOffset);
		AddFinishActions(builder, FinishActionsOffset);
		AddExitHookActions(builder, ExitHookActionsOffset);
		AddHookActions(builder, HookActionsOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIChongLouHook(builder);
	}

	public static void StartIChongLouHook(FlatBufferBuilder builder)
	{
		builder.StartTable(15);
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

	public static void AddHookMoveSpeed(FlatBufferBuilder builder, float hookMoveSpeed)
	{
		builder.AddFloat(5, hookMoveSpeed, 0.0);
	}

	public static void AddAcceleration(FlatBufferBuilder builder, float acceleration)
	{
		builder.AddFloat(6, acceleration, 0.0);
	}

	public static void AddLateralMoveSpeed(FlatBufferBuilder builder, float lateralMoveSpeed)
	{
		builder.AddFloat(7, lateralMoveSpeed, 0.0);
	}

	public static void AddLateralAccelerateTime(FlatBufferBuilder builder, float lateralAccelerateTime)
	{
		builder.AddFloat(8, lateralAccelerateTime, 0.0);
	}

	public static void AddLateralDecelerateTime(FlatBufferBuilder builder, float lateralDecelerateTime)
	{
		builder.AddFloat(9, lateralDecelerateTime, 0.0);
	}

	public static void AddMaxLateralOffset(FlatBufferBuilder builder, float maxLateralOffset)
	{
		builder.AddFloat(10, maxLateralOffset, 0.0);
	}

	public static void AddVerticalMoveSpeed(FlatBufferBuilder builder, float verticalMoveSpeed)
	{
		builder.AddFloat(11, verticalMoveSpeed, 0.0);
	}

	public static void AddVerticalAccelerateTime(FlatBufferBuilder builder, float verticalAccelerateTime)
	{
		builder.AddFloat(12, verticalAccelerateTime, 0.0);
	}

	public static void AddVerticalDecelerateTime(FlatBufferBuilder builder, float verticalDecelerateTime)
	{
		builder.AddFloat(13, verticalDecelerateTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(14, nullMask, (ushort)0);
	}

	public static Offset<IChongLouHook> EndIChongLouHook(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChongLouHook>(builder.EndTable());
	}

	public IChongLouHookT UnPack()
	{
		IChongLouHookT chongLouHookT = new IChongLouHookT();
		UnPackTo(chongLouHookT);
		return chongLouHookT;
	}

	public void UnPackTo(IChongLouHookT _o)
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
		_o.HookMoveSpeed = HookMoveSpeed;
		_o.Acceleration = Acceleration;
		_o.LateralMoveSpeed = LateralMoveSpeed;
		_o.LateralAccelerateTime = LateralAccelerateTime;
		_o.LateralDecelerateTime = LateralDecelerateTime;
		_o.MaxLateralOffset = MaxLateralOffset;
		_o.VerticalMoveSpeed = VerticalMoveSpeed;
		_o.VerticalAccelerateTime = VerticalAccelerateTime;
		_o.VerticalDecelerateTime = VerticalDecelerateTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IChongLouHook> Pack(FlatBufferBuilder builder, IChongLouHookT _o)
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
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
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
		return CreateIChongLouHook(builder, _o.Type, hookActionsOffset, exitHookActionsOffset, finishActionsOffset, clientHookActionConfigOffset, _o.HookMoveSpeed, _o.Acceleration, _o.LateralMoveSpeed, _o.LateralAccelerateTime, _o.LateralDecelerateTime, _o.MaxLateralOffset, _o.VerticalMoveSpeed, _o.VerticalAccelerateTime, _o.VerticalDecelerateTime, _o.NullMask);
	}
}
