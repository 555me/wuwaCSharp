using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISystemModuleDataSyncMotorRacing : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESyncDataSystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESyncDataSystemType.MotorRacing;
			}
			return (ESyncDataSystemType)__p.bb.Get(num + __p.bb_pos);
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

	public int VarsLength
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

	public static ISystemModuleDataSyncMotorRacing GetRootAsISystemModuleDataSyncMotorRacing(ByteBuffer _bb)
	{
		return GetRootAsISystemModuleDataSyncMotorRacing(_bb, default);
	}

	public static ISystemModuleDataSyncMotorRacing GetRootAsISystemModuleDataSyncMotorRacing(ByteBuffer _bb, ISystemModuleDataSyncMotorRacing obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISystemModuleDataSyncMotorRacing __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IMotorParkourSystemVar? Vars(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IMotorParkourSystemVar).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISystemModuleDataSyncMotorRacing> CreateISystemModuleDataSyncMotorRacing(FlatBufferBuilder builder, ESyncDataSystemType Type = ESyncDataSystemType.MotorRacing, int MotorParkourId = 0, VectorOffset VarsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddVars(builder, VarsOffset);
		AddMotorParkourId(builder, MotorParkourId);
		AddType(builder, Type);
		return EndISystemModuleDataSyncMotorRacing(builder);
	}

	public static void StartISystemModuleDataSyncMotorRacing(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESyncDataSystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMotorParkourId(FlatBufferBuilder builder, int motorParkourId)
	{
		builder.AddInt(1, motorParkourId, 0);
	}

	public static void AddVars(FlatBufferBuilder builder, VectorOffset varsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, varsOffset.Value, 0);
	}

	public static VectorOffset CreateVarsVector(FlatBufferBuilder builder, Offset<IMotorParkourSystemVar>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, Offset<IMotorParkourSystemVar>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMotorParkourSystemVar>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMotorParkourSystemVar>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMotorParkourSystemVar>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMotorParkourSystemVar>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVarsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISystemModuleDataSyncMotorRacing> EndISystemModuleDataSyncMotorRacing(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISystemModuleDataSyncMotorRacing>(builder.EndTable());
	}

	public ISystemModuleDataSyncMotorRacingT UnPack()
	{
		ISystemModuleDataSyncMotorRacingT systemModuleDataSyncMotorRacingT = new ISystemModuleDataSyncMotorRacingT();
		UnPackTo(systemModuleDataSyncMotorRacingT);
		return systemModuleDataSyncMotorRacingT;
	}

	public void UnPackTo(ISystemModuleDataSyncMotorRacingT _o)
	{
		_o.Type = Type;
		_o.MotorParkourId = MotorParkourId;
		_o.Vars = new List<IMotorParkourSystemVarT>();
		for (int i = 0; i < VarsLength; i++)
		{
			_o.Vars.Add(Vars(i).HasValue ? Vars(i).Value.UnPack() : null);
		}
	}

	public static Offset<ISystemModuleDataSyncMotorRacing> Pack(FlatBufferBuilder builder, ISystemModuleDataSyncMotorRacingT _o)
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
		VectorOffset varsOffset = default;
		if (_o.Vars != null)
		{
			Offset<IMotorParkourSystemVar>[] array = new Offset<IMotorParkourSystemVar>[_o.Vars.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IMotorParkourSystemVar.Pack(builder, _o.Vars[i]);
			}
			varsOffset = CreateVarsVector(builder, array);
		}
		return CreateISystemModuleDataSyncMotorRacing(builder, _o.Type, _o.MotorParkourId, varsOffset);
	}
}
