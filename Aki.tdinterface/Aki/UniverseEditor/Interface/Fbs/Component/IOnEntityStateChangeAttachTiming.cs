using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IOnEntityStateChangeAttachTiming : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAttachTimingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAttachTimingType.Default;
			}
			return (EAttachTimingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int StateConfigsLength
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

	public static IOnEntityStateChangeAttachTiming GetRootAsIOnEntityStateChangeAttachTiming(ByteBuffer _bb)
	{
		return GetRootAsIOnEntityStateChangeAttachTiming(_bb, default);
	}

	public static IOnEntityStateChangeAttachTiming GetRootAsIOnEntityStateChangeAttachTiming(ByteBuffer _bb, IOnEntityStateChangeAttachTiming obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOnEntityStateChangeAttachTiming __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IAttachTimingEntityStateConfig? StateConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IAttachTimingEntityStateConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IOnEntityStateChangeAttachTiming> CreateIOnEntityStateChangeAttachTiming(FlatBufferBuilder builder, EAttachTimingType Type = EAttachTimingType.Default, VectorOffset StateConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddStateConfigs(builder, StateConfigsOffset);
		AddType(builder, Type);
		return EndIOnEntityStateChangeAttachTiming(builder);
	}

	public static void StartIOnEntityStateChangeAttachTiming(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAttachTimingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStateConfigs(FlatBufferBuilder builder, VectorOffset stateConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateStateConfigsVector(FlatBufferBuilder builder, Offset<IAttachTimingEntityStateConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStateConfigsVectorBlock(FlatBufferBuilder builder, Offset<IAttachTimingEntityStateConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IAttachTimingEntityStateConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IAttachTimingEntityStateConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IAttachTimingEntityStateConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IAttachTimingEntityStateConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStateConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IOnEntityStateChangeAttachTiming> EndIOnEntityStateChangeAttachTiming(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOnEntityStateChangeAttachTiming>(builder.EndTable());
	}

	public IOnEntityStateChangeAttachTimingT UnPack()
	{
		IOnEntityStateChangeAttachTimingT onEntityStateChangeAttachTimingT = new IOnEntityStateChangeAttachTimingT();
		UnPackTo(onEntityStateChangeAttachTimingT);
		return onEntityStateChangeAttachTimingT;
	}

	public void UnPackTo(IOnEntityStateChangeAttachTimingT _o)
	{
		_o.Type = Type;
		_o.StateConfigs = new List<IAttachTimingEntityStateConfigT>();
		for (int i = 0; i < StateConfigsLength; i++)
		{
			_o.StateConfigs.Add(StateConfigs(i).HasValue ? StateConfigs(i).Value.UnPack() : null);
		}
	}

	public static Offset<IOnEntityStateChangeAttachTiming> Pack(FlatBufferBuilder builder, IOnEntityStateChangeAttachTimingT _o)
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
		VectorOffset stateConfigsOffset = default;
		if (_o.StateConfigs != null)
		{
			Offset<IAttachTimingEntityStateConfig>[] array = new Offset<IAttachTimingEntityStateConfig>[_o.StateConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IAttachTimingEntityStateConfig.Pack(builder, _o.StateConfigs[i]);
			}
			stateConfigsOffset = CreateStateConfigsVector(builder, array);
		}
		return CreateIOnEntityStateChangeAttachTiming(builder, _o.Type, stateConfigsOffset);
	}
}
