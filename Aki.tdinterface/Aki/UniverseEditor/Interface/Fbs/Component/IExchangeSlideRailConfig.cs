using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExchangeSlideRailConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MaxExchangeDistance
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxExchangeHigh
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

	public int NextRailsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IExchangeSlideRailConfig GetRootAsIExchangeSlideRailConfig(ByteBuffer _bb)
	{
		return GetRootAsIExchangeSlideRailConfig(_bb, default);
	}

	public static IExchangeSlideRailConfig GetRootAsIExchangeSlideRailConfig(ByteBuffer _bb, IExchangeSlideRailConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExchangeSlideRailConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INextSlideRail? NextRails(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(INextSlideRail).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IExchangeSlideRailConfig> CreateIExchangeSlideRailConfig(FlatBufferBuilder builder, int MaxExchangeDistance = 0, int MaxExchangeHigh = 0, VectorOffset NextRailsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddNextRails(builder, NextRailsOffset);
		AddMaxExchangeHigh(builder, MaxExchangeHigh);
		AddMaxExchangeDistance(builder, MaxExchangeDistance);
		AddNullMask(builder, NullMask);
		return EndIExchangeSlideRailConfig(builder);
	}

	public static void StartIExchangeSlideRailConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddMaxExchangeDistance(FlatBufferBuilder builder, int maxExchangeDistance)
	{
		builder.AddInt(0, maxExchangeDistance, 0);
	}

	public static void AddMaxExchangeHigh(FlatBufferBuilder builder, int maxExchangeHigh)
	{
		builder.AddInt(1, maxExchangeHigh, 0);
	}

	public static void AddNextRails(FlatBufferBuilder builder, VectorOffset nextRailsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, nextRailsOffset.Value, 0);
	}

	public static VectorOffset CreateNextRailsVector(FlatBufferBuilder builder, Offset<INextSlideRail>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNextRailsVectorBlock(FlatBufferBuilder builder, Offset<INextSlideRail>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INextSlideRail>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNextRailsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INextSlideRail>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INextSlideRail>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNextRailsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INextSlideRail>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNextRailsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IExchangeSlideRailConfig> EndIExchangeSlideRailConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExchangeSlideRailConfig>(builder.EndTable());
	}

	public IExchangeSlideRailConfigT UnPack()
	{
		IExchangeSlideRailConfigT exchangeSlideRailConfigT = new IExchangeSlideRailConfigT();
		UnPackTo(exchangeSlideRailConfigT);
		return exchangeSlideRailConfigT;
	}

	public void UnPackTo(IExchangeSlideRailConfigT _o)
	{
		_o.MaxExchangeDistance = MaxExchangeDistance;
		_o.MaxExchangeHigh = MaxExchangeHigh;
		_o.NextRails = new List<INextSlideRailT>();
		for (int i = 0; i < NextRailsLength; i++)
		{
			_o.NextRails.Add(NextRails(i).HasValue ? NextRails(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IExchangeSlideRailConfig> Pack(FlatBufferBuilder builder, IExchangeSlideRailConfigT _o)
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
		VectorOffset nextRailsOffset = default;
		if (_o.NextRails != null)
		{
			Offset<INextSlideRail>[] array = new Offset<INextSlideRail>[_o.NextRails.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = INextSlideRail.Pack(builder, _o.NextRails[i]);
			}
			nextRailsOffset = CreateNextRailsVector(builder, array);
		}
		return CreateIExchangeSlideRailConfig(builder, _o.MaxExchangeDistance, _o.MaxExchangeHigh, nextRailsOffset, _o.NullMask);
	}
}
