using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableInRangeMotorRadioOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorRadioOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorRadioOperationType.EnableAll;
			}
			return (EMotorRadioOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string RangeKey
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TMotorRadioDisableRange DisableRangeTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TMotorRadioDisableRange.NONE;
			}
			return (TMotorRadioDisableRange)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDisableInRangeMotorRadioOperation GetRootAsIDisableInRangeMotorRadioOperation(ByteBuffer _bb)
	{
		return GetRootAsIDisableInRangeMotorRadioOperation(_bb, default);
	}

	public static IDisableInRangeMotorRadioOperation GetRootAsIDisableInRangeMotorRadioOperation(ByteBuffer _bb, IDisableInRangeMotorRadioOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableInRangeMotorRadioOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRangeKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetRangeKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? DisableRangeType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMotorRadioDisableByAbsoluteRange DisableRangeTypeAsIMotorRadioDisableByAbsoluteRange()
	{
		return this.DisableRangeType<IMotorRadioDisableByAbsoluteRange>().Value;
	}

	public IMotorRadioDisableByAreaId DisableRangeTypeAsIMotorRadioDisableByAreaId()
	{
		return this.DisableRangeType<IMotorRadioDisableByAreaId>().Value;
	}

	public IMotorRadioDisableByRangeEntities DisableRangeTypeAsIMotorRadioDisableByRangeEntities()
	{
		return this.DisableRangeType<IMotorRadioDisableByRangeEntities>().Value;
	}

	public static Offset<IDisableInRangeMotorRadioOperation> CreateIDisableInRangeMotorRadioOperation(FlatBufferBuilder builder, EMotorRadioOperationType Type = EMotorRadioOperationType.EnableAll, StringOffset RangeKeyOffset = default(StringOffset), TMotorRadioDisableRange DisableRangeType_type = TMotorRadioDisableRange.NONE, int DisableRangeTypeOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDisableRangeType(builder, DisableRangeTypeOffset);
		AddRangeKey(builder, RangeKeyOffset);
		AddDisableRangeTypeType(builder, DisableRangeType_type);
		AddType(builder, Type);
		return EndIDisableInRangeMotorRadioOperation(builder);
	}

	public static void StartIDisableInRangeMotorRadioOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorRadioOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRangeKey(FlatBufferBuilder builder, StringOffset rangeKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rangeKeyOffset.Value, 0);
	}

	public static void AddDisableRangeTypeType(FlatBufferBuilder builder, TMotorRadioDisableRange disableRangeTypeType)
	{
		builder.AddByte(2, (byte)disableRangeTypeType, (byte)0);
	}

	public static void AddDisableRangeType(FlatBufferBuilder builder, int disableRangeTypeOffset)
	{
		builder.AddOffset(3, disableRangeTypeOffset, 0);
	}

	public static Offset<IDisableInRangeMotorRadioOperation> EndIDisableInRangeMotorRadioOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisableInRangeMotorRadioOperation>(builder.EndTable());
	}

	public IDisableInRangeMotorRadioOperationT UnPack()
	{
		IDisableInRangeMotorRadioOperationT disableInRangeMotorRadioOperationT = new IDisableInRangeMotorRadioOperationT();
		UnPackTo(disableInRangeMotorRadioOperationT);
		return disableInRangeMotorRadioOperationT;
	}

	public void UnPackTo(IDisableInRangeMotorRadioOperationT _o)
	{
		_o.Type = Type;
		_o.RangeKey = RangeKey;
		_o.DisableRangeType = new TMotorRadioDisableRangeUnion();
		_o.DisableRangeType.Type = DisableRangeTypeType;
		switch (DisableRangeTypeType)
		{
		case TMotorRadioDisableRange.IMotorRadioDisableByAbsoluteRange:
			_o.DisableRangeType.Value = (this.DisableRangeType<IMotorRadioDisableByAbsoluteRange>().HasValue ? this.DisableRangeType<IMotorRadioDisableByAbsoluteRange>().Value.UnPack() : null);
			break;
		case TMotorRadioDisableRange.IMotorRadioDisableByAreaId:
			_o.DisableRangeType.Value = (this.DisableRangeType<IMotorRadioDisableByAreaId>().HasValue ? this.DisableRangeType<IMotorRadioDisableByAreaId>().Value.UnPack() : null);
			break;
		case TMotorRadioDisableRange.IMotorRadioDisableByRangeEntities:
			_o.DisableRangeType.Value = (this.DisableRangeType<IMotorRadioDisableByRangeEntities>().HasValue ? this.DisableRangeType<IMotorRadioDisableByRangeEntities>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IDisableInRangeMotorRadioOperation> Pack(FlatBufferBuilder builder, IDisableInRangeMotorRadioOperationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset rangeKeyOffset = ((_o.RangeKey == null) ? default(StringOffset) : builder.CreateString(_o.RangeKey));
		TMotorRadioDisableRange disableRangeType_type = ((_o.DisableRangeType != null) ? _o.DisableRangeType.Type : TMotorRadioDisableRange.NONE);
		int disableRangeTypeOffset = ((_o.DisableRangeType != null) ? TMotorRadioDisableRangeUnion.Pack(builder, _o.DisableRangeType) : 0);
		return CreateIDisableInRangeMotorRadioOperation(builder, _o.Type, rangeKeyOffset, disableRangeType_type, disableRangeTypeOffset);
	}
}
