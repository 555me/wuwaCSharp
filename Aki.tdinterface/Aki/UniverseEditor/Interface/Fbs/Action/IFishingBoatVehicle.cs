using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFishingBoatVehicle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetVehicle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetVehicle.Current;
			}
			return (ETargetVehicle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFishingBoatVehicle GetRootAsIFishingBoatVehicle(ByteBuffer _bb)
	{
		return GetRootAsIFishingBoatVehicle(_bb, default);
	}

	public static IFishingBoatVehicle GetRootAsIFishingBoatVehicle(ByteBuffer _bb, IFishingBoatVehicle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFishingBoatVehicle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFishingBoatVehicle> CreateIFishingBoatVehicle(FlatBufferBuilder builder, ETargetVehicle Type = ETargetVehicle.Current)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFishingBoatVehicle(builder);
	}

	public static void StartIFishingBoatVehicle(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetVehicle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFishingBoatVehicle> EndIFishingBoatVehicle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFishingBoatVehicle>(builder.EndTable());
	}

	public IFishingBoatVehicleT UnPack()
	{
		IFishingBoatVehicleT fishingBoatVehicleT = new IFishingBoatVehicleT();
		UnPackTo(fishingBoatVehicleT);
		return fishingBoatVehicleT;
	}

	public void UnPackTo(IFishingBoatVehicleT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFishingBoatVehicle> Pack(FlatBufferBuilder builder, IFishingBoatVehicleT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFishingBoatVehicle(builder, _o.Type);
	}
}
