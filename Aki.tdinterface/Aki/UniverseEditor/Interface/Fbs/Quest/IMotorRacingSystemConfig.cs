using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IMotorRacingSystemConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableSystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableSystemType.GradingSystem;
			}
			return (EEnableSystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MotorParkourId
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

	public int SystemVarsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMotorRacingSystemConfig GetRootAsIMotorRacingSystemConfig(ByteBuffer _bb)
	{
		return GetRootAsIMotorRacingSystemConfig(_bb, default);
	}

	public static IMotorRacingSystemConfig GetRootAsIMotorRacingSystemConfig(ByteBuffer _bb, IMotorRacingSystemConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorRacingSystemConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IMotorParkourSystemVar? SystemVars(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IMotorParkourSystemVar).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IMotorRacingSystemConfig> CreateIMotorRacingSystemConfig(FlatBufferBuilder builder, EEnableSystemType Type = EEnableSystemType.GradingSystem, int MotorParkourId = 0, VectorOffset SystemVarsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSystemVars(builder, SystemVarsOffset);
		AddMotorParkourId(builder, MotorParkourId);
		AddType(builder, Type);
		return EndIMotorRacingSystemConfig(builder);
	}

	public static void StartIMotorRacingSystemConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EEnableSystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMotorParkourId(FlatBufferBuilder builder, int motorParkourId)
	{
		builder.AddInt(1, motorParkourId, 0);
	}

	public static void AddSystemVars(FlatBufferBuilder builder, VectorOffset systemVarsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, systemVarsOffset.Value, 0);
	}

	public static VectorOffset CreateSystemVarsVector(FlatBufferBuilder builder, Offset<IMotorParkourSystemVar>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemVarsVectorBlock(FlatBufferBuilder builder, Offset<IMotorParkourSystemVar>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMotorParkourSystemVar>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemVarsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMotorParkourSystemVar>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMotorParkourSystemVar>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemVarsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMotorParkourSystemVar>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSystemVarsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IMotorRacingSystemConfig> EndIMotorRacingSystemConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorRacingSystemConfig>(builder.EndTable());
	}

	public IMotorRacingSystemConfigT UnPack()
	{
		IMotorRacingSystemConfigT motorRacingSystemConfigT = new IMotorRacingSystemConfigT();
		UnPackTo(motorRacingSystemConfigT);
		return motorRacingSystemConfigT;
	}

	public void UnPackTo(IMotorRacingSystemConfigT _o)
	{
		_o.Type = Type;
		_o.MotorParkourId = MotorParkourId;
		_o.SystemVars = new List<IMotorParkourSystemVarT>();
		for (int i = 0; i < SystemVarsLength; i++)
		{
			_o.SystemVars.Add(SystemVars(i).HasValue ? SystemVars(i).Value.UnPack() : null);
		}
	}

	public static Offset<IMotorRacingSystemConfig> Pack(FlatBufferBuilder builder, IMotorRacingSystemConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset systemVarsOffset = default;
		if (_o.SystemVars != null)
		{
			Offset<IMotorParkourSystemVar>[] array = new Offset<IMotorParkourSystemVar>[_o.SystemVars.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IMotorParkourSystemVar.Pack(builder, _o.SystemVars[i]);
			}
			systemVarsOffset = CreateSystemVarsVector(builder, array);
		}
		return CreateIMotorRacingSystemConfig(builder, _o.Type, _o.MotorParkourId, systemVarsOffset);
	}
}
