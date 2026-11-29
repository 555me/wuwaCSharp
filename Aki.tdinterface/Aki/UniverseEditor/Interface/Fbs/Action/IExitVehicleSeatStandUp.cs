using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExitVehicleSeatStandUp : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExitVehicleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExitVehicleType.Launch;
			}
			return (EExitVehicleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExitVehicleSeatStandUp GetRootAsIExitVehicleSeatStandUp(ByteBuffer _bb)
	{
		return GetRootAsIExitVehicleSeatStandUp(_bb, default);
	}

	public static IExitVehicleSeatStandUp GetRootAsIExitVehicleSeatStandUp(ByteBuffer _bb, IExitVehicleSeatStandUp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExitVehicleSeatStandUp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IExitVehicleSeatStandUp> CreateIExitVehicleSeatStandUp(FlatBufferBuilder builder, EExitVehicleType Type = EExitVehicleType.Launch)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIExitVehicleSeatStandUp(builder);
	}

	public static void StartIExitVehicleSeatStandUp(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EExitVehicleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IExitVehicleSeatStandUp> EndIExitVehicleSeatStandUp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExitVehicleSeatStandUp>(builder.EndTable());
	}

	public IExitVehicleSeatStandUpT UnPack()
	{
		IExitVehicleSeatStandUpT exitVehicleSeatStandUpT = new IExitVehicleSeatStandUpT();
		UnPackTo(exitVehicleSeatStandUpT);
		return exitVehicleSeatStandUpT;
	}

	public void UnPackTo(IExitVehicleSeatStandUpT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IExitVehicleSeatStandUp> Pack(FlatBufferBuilder builder, IExitVehicleSeatStandUpT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIExitVehicleSeatStandUp(builder, _o.Type);
	}
}
