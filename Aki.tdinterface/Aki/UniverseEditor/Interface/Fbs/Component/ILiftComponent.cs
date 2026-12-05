using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILiftComponent : IFlatbufferObject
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

	public int InitialFloor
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

	public bool UseFloorSeqMarkMapping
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

	public ELiftBuffType CustomLiftBuffType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ELiftBuffType.DefaultLiftBuff;
			}
			return (ELiftBuffType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int StayPositionsLength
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

	public IAutoConfig? AutoConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IAutoConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int MaxSpeed
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool UniformMovement
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float TurnTime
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

	public IVectorInfo? SafePoint
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsAffectedByTimeDilation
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

	public bool IsSendEventOnArrive
	{
		get
		{
			int num = __p.__offset(26);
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

	public static ILiftComponent GetRootAsILiftComponent(ByteBuffer _bb)
	{
		return GetRootAsILiftComponent(_bb, default);
	}

	public static ILiftComponent GetRootAsILiftComponent(ByteBuffer _bb, ILiftComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiftComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IVectorInfo? StayPositions(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IVectorInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILiftComponent> CreateILiftComponent(FlatBufferBuilder builder, bool Disabled = false, int InitialFloor = 0, bool UseFloorSeqMarkMapping = false, ELiftBuffType CustomLiftBuffType = ELiftBuffType.DefaultLiftBuff, VectorOffset StayPositionsOffset = default(VectorOffset), Offset<IAutoConfig> AutoConfigOffset = default(Offset<IAutoConfig>), int MaxSpeed = 0, bool UniformMovement = false, float TurnTime = 0f, Offset<IVectorInfo> SafePointOffset = default(Offset<IVectorInfo>), bool IsAffectedByTimeDilation = false, bool IsSendEventOnArrive = false, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddSafePoint(builder, SafePointOffset);
		AddTurnTime(builder, TurnTime);
		AddMaxSpeed(builder, MaxSpeed);
		AddAutoConfig(builder, AutoConfigOffset);
		AddStayPositions(builder, StayPositionsOffset);
		AddInitialFloor(builder, InitialFloor);
		AddNullMask(builder, NullMask);
		AddIsSendEventOnArrive(builder, IsSendEventOnArrive);
		AddIsAffectedByTimeDilation(builder, IsAffectedByTimeDilation);
		AddUniformMovement(builder, UniformMovement);
		AddCustomLiftBuffType(builder, CustomLiftBuffType);
		AddUseFloorSeqMarkMapping(builder, UseFloorSeqMarkMapping);
		AddDisabled(builder, Disabled);
		return EndILiftComponent(builder);
	}

	public static void StartILiftComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddInitialFloor(FlatBufferBuilder builder, int initialFloor)
	{
		builder.AddInt(1, initialFloor, 0);
	}

	public static void AddUseFloorSeqMarkMapping(FlatBufferBuilder builder, bool useFloorSeqMarkMapping)
	{
		builder.AddBool(2, useFloorSeqMarkMapping, false);
	}

	public static void AddCustomLiftBuffType(FlatBufferBuilder builder, ELiftBuffType customLiftBuffType)
	{
		builder.AddByte(3, (byte)customLiftBuffType, (byte)0);
	}

	public static void AddStayPositions(FlatBufferBuilder builder, VectorOffset stayPositionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, stayPositionsOffset.Value, 0);
	}

	public static VectorOffset CreateStayPositionsVector(FlatBufferBuilder builder, Offset<IVectorInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStayPositionsVectorBlock(FlatBufferBuilder builder, Offset<IVectorInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IVectorInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStayPositionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IVectorInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IVectorInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStayPositionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IVectorInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStayPositionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAutoConfig(FlatBufferBuilder builder, Offset<IAutoConfig> autoConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, autoConfigOffset.Value, 0);
	}

	public static void AddMaxSpeed(FlatBufferBuilder builder, int maxSpeed)
	{
		builder.AddInt(6, maxSpeed, 0);
	}

	public static void AddUniformMovement(FlatBufferBuilder builder, bool uniformMovement)
	{
		builder.AddBool(7, uniformMovement, false);
	}

	public static void AddTurnTime(FlatBufferBuilder builder, float turnTime)
	{
		builder.AddFloat(8, turnTime, 0.0);
	}

	public static void AddSafePoint(FlatBufferBuilder builder, Offset<IVectorInfo> safePointOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, safePointOffset.Value, 0);
	}

	public static void AddIsAffectedByTimeDilation(FlatBufferBuilder builder, bool isAffectedByTimeDilation)
	{
		builder.AddBool(10, isAffectedByTimeDilation, false);
	}

	public static void AddIsSendEventOnArrive(FlatBufferBuilder builder, bool isSendEventOnArrive)
	{
		builder.AddBool(11, isSendEventOnArrive, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(12, nullMask, (byte)0);
	}

	public static Offset<ILiftComponent> EndILiftComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiftComponent>(builder.EndTable());
	}

	public ILiftComponentT UnPack()
	{
		ILiftComponentT liftComponentT = new ILiftComponentT();
		UnPackTo(liftComponentT);
		return liftComponentT;
	}

	public void UnPackTo(ILiftComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.InitialFloor = InitialFloor;
		_o.UseFloorSeqMarkMapping = UseFloorSeqMarkMapping;
		_o.CustomLiftBuffType = CustomLiftBuffType;
		_o.StayPositions = new List<IVectorInfoT>();
		for (int i = 0; i < StayPositionsLength; i++)
		{
			_o.StayPositions.Add(StayPositions(i).HasValue ? StayPositions(i).Value.UnPack() : null);
		}
		_o.AutoConfig = (AutoConfig.HasValue ? AutoConfig.Value.UnPack() : null);
		_o.MaxSpeed = MaxSpeed;
		_o.UniformMovement = UniformMovement;
		_o.TurnTime = TurnTime;
		_o.SafePoint = (SafePoint.HasValue ? SafePoint.Value.UnPack() : null);
		_o.IsAffectedByTimeDilation = IsAffectedByTimeDilation;
		_o.IsSendEventOnArrive = IsSendEventOnArrive;
		_o.NullMask = NullMask;
	}

	public static Offset<ILiftComponent> Pack(FlatBufferBuilder builder, ILiftComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset stayPositionsOffset = default;
		if (_o.StayPositions != null)
		{
			Offset<IVectorInfo>[] array = new Offset<IVectorInfo>[_o.StayPositions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IVectorInfo.Pack(builder, _o.StayPositions[i]);
			}
			stayPositionsOffset = CreateStayPositionsVector(builder, array);
		}
		Offset<IAutoConfig> autoConfigOffset = ((_o.AutoConfig == null) ? default(Offset<IAutoConfig>) : IAutoConfig.Pack(builder, _o.AutoConfig));
		Offset<IVectorInfo> safePointOffset = ((_o.SafePoint == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.SafePoint));
		return CreateILiftComponent(builder, _o.Disabled, _o.InitialFloor, _o.UseFloorSeqMarkMapping, _o.CustomLiftBuffType, stayPositionsOffset, autoConfigOffset, _o.MaxSpeed, _o.UniformMovement, _o.TurnTime, safePointOffset, _o.IsAffectedByTimeDilation, _o.IsSendEventOnArrive, _o.NullMask);
	}
}
