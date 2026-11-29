using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFastReturnMapPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidTip
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ShowButtonConditionGroupLength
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

	public TFastReturnPos DefaultPosType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TFastReturnPos.NONE;
			}
			return (TFastReturnPos)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ConditionPositionGroupLength
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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

	public static IFastReturnMapPos GetRootAsIFastReturnMapPos(ByteBuffer _bb)
	{
		return GetRootAsIFastReturnMapPos(_bb, default);
	}

	public static IFastReturnMapPos GetRootAsIFastReturnMapPos(ByteBuffer _bb, IFastReturnMapPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFastReturnMapPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidTipBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTidTipArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public IConditionGroup? ShowButtonConditionGroup(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? DefaultPos<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFastReturnEntityPos DefaultPosAsIFastReturnEntityPos()
	{
		return this.DefaultPos<IFastReturnEntityPos>().Value;
	}

	public IFastReturnGravityEntityPos DefaultPosAsIFastReturnGravityEntityPos()
	{
		return this.DefaultPos<IFastReturnGravityEntityPos>().Value;
	}

	public IConditionReturnPos? ConditionPositionGroup(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionReturnPos).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFastReturnMapPos> CreateIFastReturnMapPos(FlatBufferBuilder builder, StringOffset TidTipOffset = default(StringOffset), VectorOffset ShowButtonConditionGroupOffset = default(VectorOffset), TFastReturnPos DefaultPos_type = TFastReturnPos.NONE, int DefaultPosOffset = 0, VectorOffset ConditionPositionGroupOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddConditionPositionGroup(builder, ConditionPositionGroupOffset);
		AddDefaultPos(builder, DefaultPosOffset);
		AddShowButtonConditionGroup(builder, ShowButtonConditionGroupOffset);
		AddTidTip(builder, TidTipOffset);
		AddNullMask(builder, NullMask);
		AddDefaultPosType(builder, DefaultPos_type);
		return EndIFastReturnMapPos(builder);
	}

	public static void StartIFastReturnMapPos(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddTidTip(FlatBufferBuilder builder, StringOffset tidTipOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tidTipOffset.Value, 0);
	}

	public static void AddShowButtonConditionGroup(FlatBufferBuilder builder, VectorOffset showButtonConditionGroupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, showButtonConditionGroupOffset.Value, 0);
	}

	public static VectorOffset CreateShowButtonConditionGroupVector(FlatBufferBuilder builder, Offset<IConditionGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateShowButtonConditionGroupVectorBlock(FlatBufferBuilder builder, Offset<IConditionGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShowButtonConditionGroupVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShowButtonConditionGroupVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartShowButtonConditionGroupVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDefaultPosType(FlatBufferBuilder builder, TFastReturnPos defaultPosType)
	{
		builder.AddByte(2, (byte)defaultPosType, (byte)0);
	}

	public static void AddDefaultPos(FlatBufferBuilder builder, int defaultPosOffset)
	{
		builder.AddOffset(3, defaultPosOffset, 0);
	}

	public static void AddConditionPositionGroup(FlatBufferBuilder builder, VectorOffset conditionPositionGroupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, conditionPositionGroupOffset.Value, 0);
	}

	public static VectorOffset CreateConditionPositionGroupVector(FlatBufferBuilder builder, Offset<IConditionReturnPos>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionPositionGroupVectorBlock(FlatBufferBuilder builder, Offset<IConditionReturnPos>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionReturnPos>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionPositionGroupVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionReturnPos>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionReturnPos>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionPositionGroupVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionReturnPos>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionPositionGroupVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IFastReturnMapPos> EndIFastReturnMapPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFastReturnMapPos>(builder.EndTable());
	}

	public IFastReturnMapPosT UnPack()
	{
		IFastReturnMapPosT fastReturnMapPosT = new IFastReturnMapPosT();
		UnPackTo(fastReturnMapPosT);
		return fastReturnMapPosT;
	}

	public void UnPackTo(IFastReturnMapPosT _o)
	{
		_o.TidTip = TidTip;
		_o.ShowButtonConditionGroup = new List<IConditionGroupT>();
		for (int i = 0; i < ShowButtonConditionGroupLength; i++)
		{
			_o.ShowButtonConditionGroup.Add(ShowButtonConditionGroup(i).HasValue ? ShowButtonConditionGroup(i).Value.UnPack() : null);
		}
		_o.DefaultPos = new TFastReturnPosUnion();
		_o.DefaultPos.Type = DefaultPosType;
		switch (DefaultPosType)
		{
		case TFastReturnPos.IFastReturnEntityPos:
			_o.DefaultPos.Value = (this.DefaultPos<IFastReturnEntityPos>().HasValue ? this.DefaultPos<IFastReturnEntityPos>().Value.UnPack() : null);
			break;
		case TFastReturnPos.IFastReturnGravityEntityPos:
			_o.DefaultPos.Value = (this.DefaultPos<IFastReturnGravityEntityPos>().HasValue ? this.DefaultPos<IFastReturnGravityEntityPos>().Value.UnPack() : null);
			break;
		}
		_o.ConditionPositionGroup = new List<IConditionReturnPosT>();
		for (int j = 0; j < ConditionPositionGroupLength; j++)
		{
			_o.ConditionPositionGroup.Add(ConditionPositionGroup(j).HasValue ? ConditionPositionGroup(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IFastReturnMapPos> Pack(FlatBufferBuilder builder, IFastReturnMapPosT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidTipOffset = ((_o.TidTip == null) ? default(StringOffset) : builder.CreateString(_o.TidTip));
		VectorOffset showButtonConditionGroupOffset = default;
		if (_o.ShowButtonConditionGroup != null)
		{
			Offset<IConditionGroup>[] array = new Offset<IConditionGroup>[_o.ShowButtonConditionGroup.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IConditionGroup.Pack(builder, _o.ShowButtonConditionGroup[i]);
			}
			showButtonConditionGroupOffset = CreateShowButtonConditionGroupVector(builder, array);
		}
		TFastReturnPos defaultPos_type = ((_o.DefaultPos != null) ? _o.DefaultPos.Type : TFastReturnPos.NONE);
		int defaultPosOffset = ((_o.DefaultPos != null) ? TFastReturnPosUnion.Pack(builder, _o.DefaultPos) : 0);
		VectorOffset conditionPositionGroupOffset = default;
		if (_o.ConditionPositionGroup != null)
		{
			Offset<IConditionReturnPos>[] array2 = new Offset<IConditionReturnPos>[_o.ConditionPositionGroup.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IConditionReturnPos.Pack(builder, _o.ConditionPositionGroup[j]);
			}
			conditionPositionGroupOffset = CreateConditionPositionGroupVector(builder, array2);
		}
		return CreateIFastReturnMapPos(builder, tidTipOffset, showButtonConditionGroupOffset, defaultPos_type, defaultPosOffset, conditionPositionGroupOffset, _o.NullMask);
	}
}
