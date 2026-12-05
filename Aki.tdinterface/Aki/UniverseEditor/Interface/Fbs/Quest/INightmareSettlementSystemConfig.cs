using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct INightmareSettlementSystemConfig : IFlatbufferObject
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

	public int SystemVarsLength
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

	public static INightmareSettlementSystemConfig GetRootAsINightmareSettlementSystemConfig(ByteBuffer _bb)
	{
		return GetRootAsINightmareSettlementSystemConfig(_bb, default);
	}

	public static INightmareSettlementSystemConfig GetRootAsINightmareSettlementSystemConfig(ByteBuffer _bb, INightmareSettlementSystemConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INightmareSettlementSystemConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INightmareSettlementSystemVar? SystemVars(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(INightmareSettlementSystemVar).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<INightmareSettlementSystemConfig> CreateINightmareSettlementSystemConfig(FlatBufferBuilder builder, EEnableSystemType Type = EEnableSystemType.GradingSystem, VectorOffset SystemVarsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSystemVars(builder, SystemVarsOffset);
		AddType(builder, Type);
		return EndINightmareSettlementSystemConfig(builder);
	}

	public static void StartINightmareSettlementSystemConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEnableSystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSystemVars(FlatBufferBuilder builder, VectorOffset systemVarsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, systemVarsOffset.Value, 0);
	}

	public static VectorOffset CreateSystemVarsVector(FlatBufferBuilder builder, Offset<INightmareSettlementSystemVar>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemVarsVectorBlock(FlatBufferBuilder builder, Offset<INightmareSettlementSystemVar>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INightmareSettlementSystemVar>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemVarsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INightmareSettlementSystemVar>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INightmareSettlementSystemVar>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemVarsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INightmareSettlementSystemVar>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSystemVarsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<INightmareSettlementSystemConfig> EndINightmareSettlementSystemConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INightmareSettlementSystemConfig>(builder.EndTable());
	}

	public INightmareSettlementSystemConfigT UnPack()
	{
		INightmareSettlementSystemConfigT nightmareSettlementSystemConfigT = new INightmareSettlementSystemConfigT();
		UnPackTo(nightmareSettlementSystemConfigT);
		return nightmareSettlementSystemConfigT;
	}

	public void UnPackTo(INightmareSettlementSystemConfigT _o)
	{
		_o.Type = Type;
		_o.SystemVars = new List<INightmareSettlementSystemVarT>();
		for (int i = 0; i < SystemVarsLength; i++)
		{
			_o.SystemVars.Add(SystemVars(i).HasValue ? SystemVars(i).Value.UnPack() : null);
		}
	}

	public static Offset<INightmareSettlementSystemConfig> Pack(FlatBufferBuilder builder, INightmareSettlementSystemConfigT _o)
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
		VectorOffset systemVarsOffset = default;
		if (_o.SystemVars != null)
		{
			Offset<INightmareSettlementSystemVar>[] array = new Offset<INightmareSettlementSystemVar>[_o.SystemVars.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = INightmareSettlementSystemVar.Pack(builder, _o.SystemVars[i]);
			}
			systemVarsOffset = CreateSystemVarsVector(builder, array);
		}
		return CreateINightmareSettlementSystemConfig(builder, _o.Type, systemVarsOffset);
	}
}
