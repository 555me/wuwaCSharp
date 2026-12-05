using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOverrideAbpAnimScheme : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int OverrideConfigsLength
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

	public static IOverrideAbpAnimScheme GetRootAsIOverrideAbpAnimScheme(ByteBuffer _bb)
	{
		return GetRootAsIOverrideAbpAnimScheme(_bb, default);
	}

	public static IOverrideAbpAnimScheme GetRootAsIOverrideAbpAnimScheme(ByteBuffer _bb, IOverrideAbpAnimScheme obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOverrideAbpAnimScheme __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IOverrideAbpAnimSchemeConfig? OverrideConfigs(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IOverrideAbpAnimSchemeConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IOverrideAbpAnimScheme> CreateIOverrideAbpAnimScheme(FlatBufferBuilder builder, VectorOffset OverrideConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddOverrideConfigs(builder, OverrideConfigsOffset);
		return EndIOverrideAbpAnimScheme(builder);
	}

	public static void StartIOverrideAbpAnimScheme(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddOverrideConfigs(FlatBufferBuilder builder, VectorOffset overrideConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, overrideConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateOverrideConfigsVector(FlatBufferBuilder builder, Offset<IOverrideAbpAnimSchemeConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOverrideConfigsVectorBlock(FlatBufferBuilder builder, Offset<IOverrideAbpAnimSchemeConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IOverrideAbpAnimSchemeConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOverrideConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IOverrideAbpAnimSchemeConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IOverrideAbpAnimSchemeConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOverrideConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IOverrideAbpAnimSchemeConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOverrideConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IOverrideAbpAnimScheme> EndIOverrideAbpAnimScheme(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOverrideAbpAnimScheme>(builder.EndTable());
	}

	public IOverrideAbpAnimSchemeT UnPack()
	{
		IOverrideAbpAnimSchemeT overrideAbpAnimSchemeT = new IOverrideAbpAnimSchemeT();
		UnPackTo(overrideAbpAnimSchemeT);
		return overrideAbpAnimSchemeT;
	}

	public void UnPackTo(IOverrideAbpAnimSchemeT _o)
	{
		_o.OverrideConfigs = new List<IOverrideAbpAnimSchemeConfigT>();
		for (int i = 0; i < OverrideConfigsLength; i++)
		{
			_o.OverrideConfigs.Add(OverrideConfigs(i).HasValue ? OverrideConfigs(i).Value.UnPack() : null);
		}
	}

	public static Offset<IOverrideAbpAnimScheme> Pack(FlatBufferBuilder builder, IOverrideAbpAnimSchemeT _o)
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
		VectorOffset overrideConfigsOffset = default;
		if (_o.OverrideConfigs != null)
		{
			Offset<IOverrideAbpAnimSchemeConfig>[] array = new Offset<IOverrideAbpAnimSchemeConfig>[_o.OverrideConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IOverrideAbpAnimSchemeConfig.Pack(builder, _o.OverrideConfigs[i]);
			}
			overrideConfigsOffset = CreateOverrideConfigsVector(builder, array);
		}
		return CreateIOverrideAbpAnimScheme(builder, overrideConfigsOffset);
	}
}
