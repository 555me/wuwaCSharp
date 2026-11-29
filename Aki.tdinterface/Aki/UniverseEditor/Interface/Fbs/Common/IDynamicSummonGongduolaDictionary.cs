using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IDynamicSummonGongduolaDictionary : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ConfigsLength
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IDynamicSummonGongduolaDictionary GetRootAsIDynamicSummonGongduolaDictionary(ByteBuffer _bb)
	{
		return GetRootAsIDynamicSummonGongduolaDictionary(_bb, default);
	}

	public static IDynamicSummonGongduolaDictionary GetRootAsIDynamicSummonGongduolaDictionary(ByteBuffer _bb, IDynamicSummonGongduolaDictionary obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicSummonGongduolaDictionary __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDynamicSummonGongduolaConfig? Configs(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IDynamicSummonGongduolaConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDynamicSummonGongduolaDictionary> CreateIDynamicSummonGongduolaDictionary(FlatBufferBuilder builder, VectorOffset ConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddConfigs(builder, ConfigsOffset);
		return EndIDynamicSummonGongduolaDictionary(builder);
	}

	public static void StartIDynamicSummonGongduolaDictionary(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddConfigs(FlatBufferBuilder builder, VectorOffset configsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, configsOffset.Value, 0);
	}

	public static VectorOffset CreateConfigsVector(FlatBufferBuilder builder, Offset<IDynamicSummonGongduolaConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, Offset<IDynamicSummonGongduolaConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDynamicSummonGongduolaConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDynamicSummonGongduolaConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDynamicSummonGongduolaConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDynamicSummonGongduolaConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IDynamicSummonGongduolaDictionary> EndIDynamicSummonGongduolaDictionary(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicSummonGongduolaDictionary>(builder.EndTable());
	}

	public IDynamicSummonGongduolaDictionaryT UnPack()
	{
		IDynamicSummonGongduolaDictionaryT dynamicSummonGongduolaDictionaryT = new IDynamicSummonGongduolaDictionaryT();
		UnPackTo(dynamicSummonGongduolaDictionaryT);
		return dynamicSummonGongduolaDictionaryT;
	}

	public void UnPackTo(IDynamicSummonGongduolaDictionaryT _o)
	{
		_o.Configs = new List<IDynamicSummonGongduolaConfigT>();
		for (int i = 0; i < ConfigsLength; i++)
		{
			_o.Configs.Add(Configs(i).HasValue ? Configs(i).Value.UnPack() : null);
		}
	}

	public static Offset<IDynamicSummonGongduolaDictionary> Pack(FlatBufferBuilder builder, IDynamicSummonGongduolaDictionaryT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset configsOffset = default;
		if (_o.Configs != null)
		{
			Offset<IDynamicSummonGongduolaConfig>[] array = new Offset<IDynamicSummonGongduolaConfig>[_o.Configs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDynamicSummonGongduolaConfig.Pack(builder, _o.Configs[i]);
			}
			configsOffset = CreateConfigsVector(builder, array);
		}
		return CreateIDynamicSummonGongduolaDictionary(builder, configsOffset);
	}
}
