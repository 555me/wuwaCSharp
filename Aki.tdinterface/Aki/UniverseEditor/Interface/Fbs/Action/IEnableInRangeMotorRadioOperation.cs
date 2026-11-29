using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableInRangeMotorRadioOperation : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableInRangeMotorRadioOperation GetRootAsIEnableInRangeMotorRadioOperation(ByteBuffer _bb)
	{
		return GetRootAsIEnableInRangeMotorRadioOperation(_bb, default);
	}

	public static IEnableInRangeMotorRadioOperation GetRootAsIEnableInRangeMotorRadioOperation(ByteBuffer _bb, IEnableInRangeMotorRadioOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableInRangeMotorRadioOperation __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IEnableInRangeMotorRadioOperation> CreateIEnableInRangeMotorRadioOperation(FlatBufferBuilder builder, EMotorRadioOperationType Type = EMotorRadioOperationType.EnableAll, StringOffset RangeKeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRangeKey(builder, RangeKeyOffset);
		AddType(builder, Type);
		return EndIEnableInRangeMotorRadioOperation(builder);
	}

	public static void StartIEnableInRangeMotorRadioOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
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

	public static Offset<IEnableInRangeMotorRadioOperation> EndIEnableInRangeMotorRadioOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableInRangeMotorRadioOperation>(builder.EndTable());
	}

	public IEnableInRangeMotorRadioOperationT UnPack()
	{
		IEnableInRangeMotorRadioOperationT enableInRangeMotorRadioOperationT = new IEnableInRangeMotorRadioOperationT();
		UnPackTo(enableInRangeMotorRadioOperationT);
		return enableInRangeMotorRadioOperationT;
	}

	public void UnPackTo(IEnableInRangeMotorRadioOperationT _o)
	{
		_o.Type = Type;
		_o.RangeKey = RangeKey;
	}

	public static Offset<IEnableInRangeMotorRadioOperation> Pack(FlatBufferBuilder builder, IEnableInRangeMotorRadioOperationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset rangeKeyOffset = ((_o.RangeKey == null) ? default(StringOffset) : builder.CreateString(_o.RangeKey));
		return CreateIEnableInRangeMotorRadioOperation(builder, _o.Type, rangeKeyOffset);
	}
}
