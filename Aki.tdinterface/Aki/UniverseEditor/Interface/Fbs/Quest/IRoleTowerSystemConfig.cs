using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRoleTowerSystemConfig : IFlatbufferObject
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

	public int VarsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRoleTowerSystemConfig GetRootAsIRoleTowerSystemConfig(ByteBuffer _bb)
	{
		return GetRootAsIRoleTowerSystemConfig(_bb, default);
	}

	public static IRoleTowerSystemConfig GetRootAsIRoleTowerSystemConfig(ByteBuffer _bb, IRoleTowerSystemConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleTowerSystemConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IRoleTowerSystemVar? Vars(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IRoleTowerSystemVar).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IRoleTowerSystemConfig> CreateIRoleTowerSystemConfig(FlatBufferBuilder builder, EEnableSystemType Type = EEnableSystemType.GradingSystem, VectorOffset VarsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddVars(builder, VarsOffset);
		AddType(builder, Type);
		return EndIRoleTowerSystemConfig(builder);
	}

	public static void StartIRoleTowerSystemConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEnableSystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVars(FlatBufferBuilder builder, VectorOffset varsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, varsOffset.Value, 0);
	}

	public static VectorOffset CreateVarsVector(FlatBufferBuilder builder, Offset<IRoleTowerSystemVar>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, Offset<IRoleTowerSystemVar>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IRoleTowerSystemVar>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IRoleTowerSystemVar>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IRoleTowerSystemVar>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IRoleTowerSystemVar>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVarsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IRoleTowerSystemConfig> EndIRoleTowerSystemConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleTowerSystemConfig>(builder.EndTable());
	}

	public IRoleTowerSystemConfigT UnPack()
	{
		IRoleTowerSystemConfigT roleTowerSystemConfigT = new IRoleTowerSystemConfigT();
		UnPackTo(roleTowerSystemConfigT);
		return roleTowerSystemConfigT;
	}

	public void UnPackTo(IRoleTowerSystemConfigT _o)
	{
		_o.Type = Type;
		_o.Vars = new List<IRoleTowerSystemVarT>();
		for (int i = 0; i < VarsLength; i++)
		{
			_o.Vars.Add(Vars(i).HasValue ? Vars(i).Value.UnPack() : null);
		}
	}

	public static Offset<IRoleTowerSystemConfig> Pack(FlatBufferBuilder builder, IRoleTowerSystemConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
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
			Offset<IRoleTowerSystemVar>[] array = new Offset<IRoleTowerSystemVar>[_o.Vars.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IRoleTowerSystemVar.Pack(builder, _o.Vars[i]);
			}
			varsOffset = CreateVarsVector(builder, array);
		}
		return CreateIRoleTowerSystemConfig(builder, _o.Type, varsOffset);
	}
}
