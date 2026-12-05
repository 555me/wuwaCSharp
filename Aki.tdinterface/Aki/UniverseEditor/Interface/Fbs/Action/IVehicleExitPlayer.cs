using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleExitPlayer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool DestroyVehicle
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TExitVehicleType ExitTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TExitVehicleType.NONE;
			}
			return (TExitVehicleType)__p.bb.Get(num + __p.bb_pos);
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

	public static IVehicleExitPlayer GetRootAsIVehicleExitPlayer(ByteBuffer _bb)
	{
		return GetRootAsIVehicleExitPlayer(_bb, default);
	}

	public static IVehicleExitPlayer GetRootAsIVehicleExitPlayer(ByteBuffer _bb, IVehicleExitPlayer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleExitPlayer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ExitType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IExitVehicleLaunch ExitTypeAsIExitVehicleLaunch()
	{
		return this.ExitType<IExitVehicleLaunch>().Value;
	}

	public IExitVehicleSeatStandUp ExitTypeAsIExitVehicleSeatStandUp()
	{
		return this.ExitType<IExitVehicleSeatStandUp>().Value;
	}

	public IExitVehicleStandUp ExitTypeAsIExitVehicleStandUp()
	{
		return this.ExitType<IExitVehicleStandUp>().Value;
	}

	public IExitVehicleTeleport ExitTypeAsIExitVehicleTeleport()
	{
		return this.ExitType<IExitVehicleTeleport>().Value;
	}

	public static Offset<IVehicleExitPlayer> CreateIVehicleExitPlayer(FlatBufferBuilder builder, bool DestroyVehicle = false, TExitVehicleType ExitType_type = TExitVehicleType.NONE, int ExitTypeOffset = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddExitType(builder, ExitTypeOffset);
		AddNullMask(builder, NullMask);
		AddExitTypeType(builder, ExitType_type);
		AddDestroyVehicle(builder, DestroyVehicle);
		return EndIVehicleExitPlayer(builder);
	}

	public static void StartIVehicleExitPlayer(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDestroyVehicle(FlatBufferBuilder builder, bool destroyVehicle)
	{
		builder.AddBool(0, destroyVehicle, false);
	}

	public static void AddExitTypeType(FlatBufferBuilder builder, TExitVehicleType exitTypeType)
	{
		builder.AddByte(1, (byte)exitTypeType, (byte)0);
	}

	public static void AddExitType(FlatBufferBuilder builder, int exitTypeOffset)
	{
		builder.AddOffset(2, exitTypeOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IVehicleExitPlayer> EndIVehicleExitPlayer(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleExitPlayer>(builder.EndTable());
	}

	public IVehicleExitPlayerT UnPack()
	{
		IVehicleExitPlayerT vehicleExitPlayerT = new IVehicleExitPlayerT();
		UnPackTo(vehicleExitPlayerT);
		return vehicleExitPlayerT;
	}

	public void UnPackTo(IVehicleExitPlayerT _o)
	{
		_o.DestroyVehicle = DestroyVehicle;
		_o.ExitType = new TExitVehicleTypeUnion();
		_o.ExitType.Type = ExitTypeType;
		switch (ExitTypeType)
		{
		case TExitVehicleType.IExitVehicleLaunch:
			_o.ExitType.Value = (this.ExitType<IExitVehicleLaunch>().HasValue ? this.ExitType<IExitVehicleLaunch>().Value.UnPack() : null);
			break;
		case TExitVehicleType.IExitVehicleSeatStandUp:
			_o.ExitType.Value = (this.ExitType<IExitVehicleSeatStandUp>().HasValue ? this.ExitType<IExitVehicleSeatStandUp>().Value.UnPack() : null);
			break;
		case TExitVehicleType.IExitVehicleStandUp:
			_o.ExitType.Value = (this.ExitType<IExitVehicleStandUp>().HasValue ? this.ExitType<IExitVehicleStandUp>().Value.UnPack() : null);
			break;
		case TExitVehicleType.IExitVehicleTeleport:
			_o.ExitType.Value = (this.ExitType<IExitVehicleTeleport>().HasValue ? this.ExitType<IExitVehicleTeleport>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IVehicleExitPlayer> Pack(FlatBufferBuilder builder, IVehicleExitPlayerT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TExitVehicleType exitType_type = ((_o.ExitType != null) ? _o.ExitType.Type : TExitVehicleType.NONE);
		int exitTypeOffset = ((_o.ExitType != null) ? TExitVehicleTypeUnion.Pack(builder, _o.ExitType) : 0);
		return CreateIVehicleExitPlayer(builder, _o.DestroyVehicle, exitType_type, exitTypeOffset, _o.NullMask);
	}
}
