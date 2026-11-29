using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISunSpiritBlockExtraRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExtraRangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExtraRangeType.SunSpiritBlock;
			}
			return (EExtraRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICylinderTriggerShape? CylinderRange
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICylinderTriggerShape).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISunSpiritBlockExtraRange GetRootAsISunSpiritBlockExtraRange(ByteBuffer _bb)
	{
		return GetRootAsISunSpiritBlockExtraRange(_bb, default);
	}

	public static ISunSpiritBlockExtraRange GetRootAsISunSpiritBlockExtraRange(ByteBuffer _bb, ISunSpiritBlockExtraRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISunSpiritBlockExtraRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISunSpiritBlockExtraRange> CreateISunSpiritBlockExtraRange(FlatBufferBuilder builder, EExtraRangeType Type = EExtraRangeType.SunSpiritBlock, Offset<ICylinderTriggerShape> CylinderRangeOffset = default(Offset<ICylinderTriggerShape>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCylinderRange(builder, CylinderRangeOffset);
		AddType(builder, Type);
		return EndISunSpiritBlockExtraRange(builder);
	}

	public static void StartISunSpiritBlockExtraRange(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExtraRangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCylinderRange(FlatBufferBuilder builder, Offset<ICylinderTriggerShape> cylinderRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, cylinderRangeOffset.Value, 0);
	}

	public static Offset<ISunSpiritBlockExtraRange> EndISunSpiritBlockExtraRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISunSpiritBlockExtraRange>(builder.EndTable());
	}

	public ISunSpiritBlockExtraRangeT UnPack()
	{
		ISunSpiritBlockExtraRangeT sunSpiritBlockExtraRangeT = new ISunSpiritBlockExtraRangeT();
		UnPackTo(sunSpiritBlockExtraRangeT);
		return sunSpiritBlockExtraRangeT;
	}

	public void UnPackTo(ISunSpiritBlockExtraRangeT _o)
	{
		_o.Type = Type;
		_o.CylinderRange = (CylinderRange.HasValue ? CylinderRange.Value.UnPack() : null);
	}

	public static Offset<ISunSpiritBlockExtraRange> Pack(FlatBufferBuilder builder, ISunSpiritBlockExtraRangeT _o)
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
		Offset<ICylinderTriggerShape> cylinderRangeOffset = ((_o.CylinderRange == null) ? default(Offset<ICylinderTriggerShape>) : ICylinderTriggerShape.Pack(builder, _o.CylinderRange));
		return CreateISunSpiritBlockExtraRange(builder, _o.Type, cylinderRangeOffset);
	}
}
