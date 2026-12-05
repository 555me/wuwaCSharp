using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDriveMotorInSpecConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TMotorParamsChangeConfig MotorParamsChangeConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TMotorParamsChangeConfig.NONE;
			}
			return (TMotorParamsChangeConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsEnableNitrogen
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

	public int DisableInputLength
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

	public float Duration
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool IsAffectedByTimeStop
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

	public bool CanBeInterrupted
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

	public static IDriveMotorInSpecConfig GetRootAsIDriveMotorInSpecConfig(ByteBuffer _bb)
	{
		return GetRootAsIDriveMotorInSpecConfig(_bb, default);
	}

	public static IDriveMotorInSpecConfig GetRootAsIDriveMotorInSpecConfig(ByteBuffer _bb, IDriveMotorInSpecConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDriveMotorInSpecConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MotorParamsChangeConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMotorSpeedDownConfig MotorParamsChangeConfigAsIMotorSpeedDownConfig()
	{
		return this.MotorParamsChangeConfig<IMotorSpeedDownConfig>().Value;
	}

	public IMotorSpeedUpConfig MotorParamsChangeConfigAsIMotorSpeedUpConfig()
	{
		return this.MotorParamsChangeConfig<IMotorSpeedUpConfig>().Value;
	}

	public EPlayerInputConstraintType DisableInput(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return EPlayerInputConstraintType.Left;
		}
		return (EPlayerInputConstraintType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EPlayerInputConstraintType> GetDisableInputBytes()
	{
		return __p.__vector_as_span<EPlayerInputConstraintType>(10, 1);
	}

	public EPlayerInputConstraintType[] GetDisableInputArray()
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EPlayerInputConstraintType[] array = new EPlayerInputConstraintType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EPlayerInputConstraintType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<IDriveMotorInSpecConfig> CreateIDriveMotorInSpecConfig(FlatBufferBuilder builder, TMotorParamsChangeConfig MotorParamsChangeConfig_type = TMotorParamsChangeConfig.NONE, int MotorParamsChangeConfigOffset = 0, bool IsEnableNitrogen = false, VectorOffset DisableInputOffset = default(VectorOffset), float Duration = 0f, bool IsAffectedByTimeStop = false, bool CanBeInterrupted = false, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddDuration(builder, Duration);
		AddDisableInput(builder, DisableInputOffset);
		AddMotorParamsChangeConfig(builder, MotorParamsChangeConfigOffset);
		AddNullMask(builder, NullMask);
		AddCanBeInterrupted(builder, CanBeInterrupted);
		AddIsAffectedByTimeStop(builder, IsAffectedByTimeStop);
		AddIsEnableNitrogen(builder, IsEnableNitrogen);
		AddMotorParamsChangeConfigType(builder, MotorParamsChangeConfig_type);
		return EndIDriveMotorInSpecConfig(builder);
	}

	public static void StartIDriveMotorInSpecConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddMotorParamsChangeConfigType(FlatBufferBuilder builder, TMotorParamsChangeConfig motorParamsChangeConfigType)
	{
		builder.AddByte(0, (byte)motorParamsChangeConfigType, (byte)0);
	}

	public static void AddMotorParamsChangeConfig(FlatBufferBuilder builder, int motorParamsChangeConfigOffset)
	{
		builder.AddOffset(1, motorParamsChangeConfigOffset, 0);
	}

	public static void AddIsEnableNitrogen(FlatBufferBuilder builder, bool isEnableNitrogen)
	{
		builder.AddBool(2, isEnableNitrogen, false);
	}

	public static void AddDisableInput(FlatBufferBuilder builder, VectorOffset disableInputOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, disableInputOffset.Value, 0);
	}

	public static VectorOffset CreateDisableInputVector(FlatBufferBuilder builder, EPlayerInputConstraintType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableInputVectorBlock(FlatBufferBuilder builder, EPlayerInputConstraintType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EPlayerInputConstraintType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableInputVectorBlock(FlatBufferBuilder builder, ArraySegment<EPlayerInputConstraintType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EPlayerInputConstraintType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableInputVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EPlayerInputConstraintType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDisableInputVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(4, duration, 0.0);
	}

	public static void AddIsAffectedByTimeStop(FlatBufferBuilder builder, bool isAffectedByTimeStop)
	{
		builder.AddBool(5, isAffectedByTimeStop, false);
	}

	public static void AddCanBeInterrupted(FlatBufferBuilder builder, bool canBeInterrupted)
	{
		builder.AddBool(6, canBeInterrupted, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IDriveMotorInSpecConfig> EndIDriveMotorInSpecConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDriveMotorInSpecConfig>(builder.EndTable());
	}

	public IDriveMotorInSpecConfigT UnPack()
	{
		IDriveMotorInSpecConfigT driveMotorInSpecConfigT = new IDriveMotorInSpecConfigT();
		UnPackTo(driveMotorInSpecConfigT);
		return driveMotorInSpecConfigT;
	}

	public void UnPackTo(IDriveMotorInSpecConfigT _o)
	{
		_o.MotorParamsChangeConfig = new TMotorParamsChangeConfigUnion();
		_o.MotorParamsChangeConfig.Type = MotorParamsChangeConfigType;
		switch (MotorParamsChangeConfigType)
		{
		case TMotorParamsChangeConfig.IMotorSpeedDownConfig:
			_o.MotorParamsChangeConfig.Value = (this.MotorParamsChangeConfig<IMotorSpeedDownConfig>().HasValue ? this.MotorParamsChangeConfig<IMotorSpeedDownConfig>().Value.UnPack() : null);
			break;
		case TMotorParamsChangeConfig.IMotorSpeedUpConfig:
			_o.MotorParamsChangeConfig.Value = (this.MotorParamsChangeConfig<IMotorSpeedUpConfig>().HasValue ? this.MotorParamsChangeConfig<IMotorSpeedUpConfig>().Value.UnPack() : null);
			break;
		}
		_o.IsEnableNitrogen = IsEnableNitrogen;
		_o.DisableInput = new List<EPlayerInputConstraintType>();
		for (int i = 0; i < DisableInputLength; i++)
		{
			_o.DisableInput.Add(DisableInput(i));
		}
		_o.Duration = Duration;
		_o.IsAffectedByTimeStop = IsAffectedByTimeStop;
		_o.CanBeInterrupted = CanBeInterrupted;
		_o.NullMask = NullMask;
	}

	public static Offset<IDriveMotorInSpecConfig> Pack(FlatBufferBuilder builder, IDriveMotorInSpecConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TMotorParamsChangeConfig motorParamsChangeConfig_type = ((_o.MotorParamsChangeConfig != null) ? _o.MotorParamsChangeConfig.Type : TMotorParamsChangeConfig.NONE);
		int motorParamsChangeConfigOffset = ((_o.MotorParamsChangeConfig != null) ? TMotorParamsChangeConfigUnion.Pack(builder, _o.MotorParamsChangeConfig) : 0);
		VectorOffset disableInputOffset = default;
		if (_o.DisableInput != null)
		{
			EPlayerInputConstraintType[] data = _o.DisableInput.ToArray();
			disableInputOffset = CreateDisableInputVector(builder, data);
		}
		return CreateIDriveMotorInSpecConfig(builder, motorParamsChangeConfig_type, motorParamsChangeConfigOffset, _o.IsEnableNitrogen, disableInputOffset, _o.Duration, _o.IsAffectedByTimeStop, _o.CanBeInterrupted, _o.NullMask);
	}
}
