using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISummonEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ISummonVehicle? SummonEntityConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ISummonVehicle).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISummonEntity GetRootAsISummonEntity(ByteBuffer _bb)
	{
		return GetRootAsISummonEntity(_bb, default);
	}

	public static ISummonEntity GetRootAsISummonEntity(ByteBuffer _bb, ISummonEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISummonEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISummonEntity> CreateISummonEntity(FlatBufferBuilder builder, Offset<ISummonVehicle> SummonEntityConfigOffset = default(Offset<ISummonVehicle>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddSummonEntityConfig(builder, SummonEntityConfigOffset);
		return EndISummonEntity(builder);
	}

	public static void StartISummonEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddSummonEntityConfig(FlatBufferBuilder builder, Offset<ISummonVehicle> summonEntityConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, summonEntityConfigOffset.Value, 0);
	}

	public static Offset<ISummonEntity> EndISummonEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISummonEntity>(builder.EndTable());
	}

	public ISummonEntityT UnPack()
	{
		ISummonEntityT summonEntityT = new ISummonEntityT();
		UnPackTo(summonEntityT);
		return summonEntityT;
	}

	public void UnPackTo(ISummonEntityT _o)
	{
		_o.SummonEntityConfig = (SummonEntityConfig.HasValue ? SummonEntityConfig.Value.UnPack() : null);
	}

	public static Offset<ISummonEntity> Pack(FlatBufferBuilder builder, ISummonEntityT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISummonVehicle> summonEntityConfigOffset = ((_o.SummonEntityConfig == null) ? default(Offset<ISummonVehicle>) : ISummonVehicle.Pack(builder, _o.SummonEntityConfig));
		return CreateISummonEntity(builder, summonEntityConfigOffset);
	}
}
