using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleControlType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleControlType.EnterPathMoving;
			}
			return (EVehicleControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVehicleControlType GetRootAsIVehicleControlType(ByteBuffer _bb)
	{
		return GetRootAsIVehicleControlType(_bb, default);
	}

	public static IVehicleControlType GetRootAsIVehicleControlType(ByteBuffer _bb, IVehicleControlType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleControlType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVehicleControlType> CreateIVehicleControlType(FlatBufferBuilder builder, EVehicleControlType Type = EVehicleControlType.EnterPathMoving)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVehicleControlType(builder);
	}

	public static void StartIVehicleControlType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVehicleControlType> EndIVehicleControlType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleControlType>(builder.EndTable());
	}

	public IVehicleControlTypeT UnPack()
	{
		IVehicleControlTypeT vehicleControlTypeT = new IVehicleControlTypeT();
		UnPackTo(vehicleControlTypeT);
		return vehicleControlTypeT;
	}

	public void UnPackTo(IVehicleControlTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVehicleControlType> Pack(FlatBufferBuilder builder, IVehicleControlTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVehicleControlType(builder, _o.Type);
	}
}
