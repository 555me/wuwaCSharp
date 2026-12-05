using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBuffArea : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEffectAreaType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEffectAreaType.BuffArea;
			}
			return (EEffectAreaType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BuffConfigsLength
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

	public static IBuffArea GetRootAsIBuffArea(ByteBuffer _bb)
	{
		return GetRootAsIBuffArea(_bb, default);
	}

	public static IBuffArea GetRootAsIBuffArea(ByteBuffer _bb, IBuffArea obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBuffArea __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IBuffAreaStateConfig? BuffConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IBuffAreaStateConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IBuffArea> CreateIBuffArea(FlatBufferBuilder builder, EEffectAreaType Type = EEffectAreaType.BuffArea, VectorOffset BuffConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBuffConfigs(builder, BuffConfigsOffset);
		AddType(builder, Type);
		return EndIBuffArea(builder);
	}

	public static void StartIBuffArea(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEffectAreaType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBuffConfigs(FlatBufferBuilder builder, VectorOffset buffConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, buffConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateBuffConfigsVector(FlatBufferBuilder builder, Offset<IBuffAreaStateConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffConfigsVectorBlock(FlatBufferBuilder builder, Offset<IBuffAreaStateConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IBuffAreaStateConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IBuffAreaStateConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IBuffAreaStateConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IBuffAreaStateConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBuffConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IBuffArea> EndIBuffArea(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBuffArea>(builder.EndTable());
	}

	public IBuffAreaT UnPack()
	{
		IBuffAreaT buffAreaT = new IBuffAreaT();
		UnPackTo(buffAreaT);
		return buffAreaT;
	}

	public void UnPackTo(IBuffAreaT _o)
	{
		_o.Type = Type;
		_o.BuffConfigs = new List<IBuffAreaStateConfigT>();
		for (int i = 0; i < BuffConfigsLength; i++)
		{
			_o.BuffConfigs.Add(BuffConfigs(i).HasValue ? BuffConfigs(i).Value.UnPack() : null);
		}
	}

	public static Offset<IBuffArea> Pack(FlatBufferBuilder builder, IBuffAreaT _o)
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
		VectorOffset buffConfigsOffset = default;
		if (_o.BuffConfigs != null)
		{
			Offset<IBuffAreaStateConfig>[] array = new Offset<IBuffAreaStateConfig>[_o.BuffConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IBuffAreaStateConfig.Pack(builder, _o.BuffConfigs[i]);
			}
			buffConfigsOffset = CreateBuffConfigsVector(builder, array);
		}
		return CreateIBuffArea(builder, _o.Type, buffConfigsOffset);
	}
}
