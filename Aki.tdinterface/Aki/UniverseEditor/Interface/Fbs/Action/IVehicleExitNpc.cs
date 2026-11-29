using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleExitNpc : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TargetNpc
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVehicleExitNpc GetRootAsIVehicleExitNpc(ByteBuffer _bb)
	{
		return GetRootAsIVehicleExitNpc(_bb, default);
	}

	public static IVehicleExitNpc GetRootAsIVehicleExitNpc(ByteBuffer _bb, IVehicleExitNpc obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleExitNpc __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IVehicleExitNpc> CreateIVehicleExitNpc(FlatBufferBuilder builder, int TargetNpc = 0, TExitVehicleType ExitType_type = TExitVehicleType.NONE, int ExitTypeOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddExitType(builder, ExitTypeOffset);
		AddTargetNpc(builder, TargetNpc);
		AddExitTypeType(builder, ExitType_type);
		return EndIVehicleExitNpc(builder);
	}

	public static void StartIVehicleExitNpc(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTargetNpc(FlatBufferBuilder builder, int targetNpc)
	{
		builder.AddInt(0, targetNpc, 0);
	}

	public static void AddExitTypeType(FlatBufferBuilder builder, TExitVehicleType exitTypeType)
	{
		builder.AddByte(1, (byte)exitTypeType, (byte)0);
	}

	public static void AddExitType(FlatBufferBuilder builder, int exitTypeOffset)
	{
		builder.AddOffset(2, exitTypeOffset, 0);
	}

	public static Offset<IVehicleExitNpc> EndIVehicleExitNpc(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleExitNpc>(builder.EndTable());
	}

	public IVehicleExitNpcT UnPack()
	{
		IVehicleExitNpcT vehicleExitNpcT = new IVehicleExitNpcT();
		UnPackTo(vehicleExitNpcT);
		return vehicleExitNpcT;
	}

	public void UnPackTo(IVehicleExitNpcT _o)
	{
		_o.TargetNpc = TargetNpc;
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
	}

	public static Offset<IVehicleExitNpc> Pack(FlatBufferBuilder builder, IVehicleExitNpcT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TExitVehicleType exitType_type = ((_o.ExitType != null) ? _o.ExitType.Type : TExitVehicleType.NONE);
		int exitTypeOffset = ((_o.ExitType != null) ? TExitVehicleTypeUnion.Pack(builder, _o.ExitType) : 0);
		return CreateIVehicleExitNpc(builder, _o.TargetNpc, exitType_type, exitTypeOffset);
	}
}
