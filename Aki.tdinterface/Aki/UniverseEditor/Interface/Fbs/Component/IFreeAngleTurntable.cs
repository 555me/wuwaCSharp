using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFreeAngleTurntable : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EControllerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EControllerType.FreeAngle;
			}
			return (EControllerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RotationSpeed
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

	public int ItemConfigLength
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

	public int IntervalAngle
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFreeAngleTurntable GetRootAsIFreeAngleTurntable(ByteBuffer _bb)
	{
		return GetRootAsIFreeAngleTurntable(_bb, default);
	}

	public static IFreeAngleTurntable GetRootAsIFreeAngleTurntable(ByteBuffer _bb, IFreeAngleTurntable obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFreeAngleTurntable __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IFreeAngleItem? ItemConfig(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IFreeAngleItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFreeAngleTurntable> CreateIFreeAngleTurntable(FlatBufferBuilder builder, EControllerType Type = EControllerType.FreeAngle, int RotationSpeed = 0, VectorOffset ItemConfigOffset = default(VectorOffset), int IntervalAngle = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddIntervalAngle(builder, IntervalAngle);
		AddItemConfig(builder, ItemConfigOffset);
		AddRotationSpeed(builder, RotationSpeed);
		AddType(builder, Type);
		return EndIFreeAngleTurntable(builder);
	}

	public static void StartIFreeAngleTurntable(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EControllerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRotationSpeed(FlatBufferBuilder builder, int rotationSpeed)
	{
		builder.AddInt(1, rotationSpeed, 0);
	}

	public static void AddItemConfig(FlatBufferBuilder builder, VectorOffset itemConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, itemConfigOffset.Value, 0);
	}

	public static VectorOffset CreateItemConfigVector(FlatBufferBuilder builder, Offset<IFreeAngleItem>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateItemConfigVectorBlock(FlatBufferBuilder builder, Offset<IFreeAngleItem>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFreeAngleItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFreeAngleItem>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFreeAngleItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFreeAngleItem>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartItemConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIntervalAngle(FlatBufferBuilder builder, int intervalAngle)
	{
		builder.AddInt(3, intervalAngle, 0);
	}

	public static Offset<IFreeAngleTurntable> EndIFreeAngleTurntable(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFreeAngleTurntable>(builder.EndTable());
	}

	public IFreeAngleTurntableT UnPack()
	{
		IFreeAngleTurntableT freeAngleTurntableT = new IFreeAngleTurntableT();
		UnPackTo(freeAngleTurntableT);
		return freeAngleTurntableT;
	}

	public void UnPackTo(IFreeAngleTurntableT _o)
	{
		_o.Type = Type;
		_o.RotationSpeed = RotationSpeed;
		_o.ItemConfig = new List<IFreeAngleItemT>();
		for (int i = 0; i < ItemConfigLength; i++)
		{
			_o.ItemConfig.Add(ItemConfig(i).HasValue ? ItemConfig(i).Value.UnPack() : null);
		}
		_o.IntervalAngle = IntervalAngle;
	}

	public static Offset<IFreeAngleTurntable> Pack(FlatBufferBuilder builder, IFreeAngleTurntableT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset itemConfigOffset = default;
		if (_o.ItemConfig != null)
		{
			Offset<IFreeAngleItem>[] array = new Offset<IFreeAngleItem>[_o.ItemConfig.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IFreeAngleItem.Pack(builder, _o.ItemConfig[i]);
			}
			itemConfigOffset = CreateItemConfigVector(builder, array);
		}
		return CreateIFreeAngleTurntable(builder, _o.Type, _o.RotationSpeed, itemConfigOffset, _o.IntervalAngle);
	}
}
