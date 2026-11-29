using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportToAndEnterVehicle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ITeleportToAndEnterFishingBoat? ToVehicle
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ITeleportToAndEnterFishingBoat).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITeleportToAndEnterVehicle GetRootAsITeleportToAndEnterVehicle(ByteBuffer _bb)
	{
		return GetRootAsITeleportToAndEnterVehicle(_bb, default);
	}

	public static ITeleportToAndEnterVehicle GetRootAsITeleportToAndEnterVehicle(ByteBuffer _bb, ITeleportToAndEnterVehicle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportToAndEnterVehicle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportToAndEnterVehicle> CreateITeleportToAndEnterVehicle(FlatBufferBuilder builder, Offset<ITeleportToAndEnterFishingBoat> ToVehicleOffset = default(Offset<ITeleportToAndEnterFishingBoat>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddToVehicle(builder, ToVehicleOffset);
		return EndITeleportToAndEnterVehicle(builder);
	}

	public static void StartITeleportToAndEnterVehicle(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddToVehicle(FlatBufferBuilder builder, Offset<ITeleportToAndEnterFishingBoat> toVehicleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, toVehicleOffset.Value, 0);
	}

	public static Offset<ITeleportToAndEnterVehicle> EndITeleportToAndEnterVehicle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportToAndEnterVehicle>(builder.EndTable());
	}

	public ITeleportToAndEnterVehicleT UnPack()
	{
		ITeleportToAndEnterVehicleT teleportToAndEnterVehicleT = new ITeleportToAndEnterVehicleT();
		UnPackTo(teleportToAndEnterVehicleT);
		return teleportToAndEnterVehicleT;
	}

	public void UnPackTo(ITeleportToAndEnterVehicleT _o)
	{
		_o.ToVehicle = (ToVehicle.HasValue ? ToVehicle.Value.UnPack() : null);
	}

	public static Offset<ITeleportToAndEnterVehicle> Pack(FlatBufferBuilder builder, ITeleportToAndEnterVehicleT _o)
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
		Offset<ITeleportToAndEnterFishingBoat> toVehicleOffset = ((_o.ToVehicle == null) ? default(Offset<ITeleportToAndEnterFishingBoat>) : ITeleportToAndEnterFishingBoat.Pack(builder, _o.ToVehicle));
		return CreateITeleportToAndEnterVehicle(builder, toVehicleOffset);
	}
}
