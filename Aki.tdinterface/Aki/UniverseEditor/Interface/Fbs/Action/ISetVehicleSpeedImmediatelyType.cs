using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetVehicleSpeedImmediatelyType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetVehicleSpeedImmediatelyType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetVehicleSpeedImmediatelyType.TotalSpeed;
			}
			return (ESetVehicleSpeedImmediatelyType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetVehicleSpeedImmediatelyType GetRootAsISetVehicleSpeedImmediatelyType(ByteBuffer _bb)
	{
		return GetRootAsISetVehicleSpeedImmediatelyType(_bb, default);
	}

	public static ISetVehicleSpeedImmediatelyType GetRootAsISetVehicleSpeedImmediatelyType(ByteBuffer _bb, ISetVehicleSpeedImmediatelyType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetVehicleSpeedImmediatelyType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetVehicleSpeedImmediatelyType> CreateISetVehicleSpeedImmediatelyType(FlatBufferBuilder builder, ESetVehicleSpeedImmediatelyType Type = ESetVehicleSpeedImmediatelyType.TotalSpeed)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISetVehicleSpeedImmediatelyType(builder);
	}

	public static void StartISetVehicleSpeedImmediatelyType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESetVehicleSpeedImmediatelyType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISetVehicleSpeedImmediatelyType> EndISetVehicleSpeedImmediatelyType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetVehicleSpeedImmediatelyType>(builder.EndTable());
	}

	public ISetVehicleSpeedImmediatelyTypeT UnPack()
	{
		ISetVehicleSpeedImmediatelyTypeT setVehicleSpeedImmediatelyTypeT = new ISetVehicleSpeedImmediatelyTypeT();
		UnPackTo(setVehicleSpeedImmediatelyTypeT);
		return setVehicleSpeedImmediatelyTypeT;
	}

	public void UnPackTo(ISetVehicleSpeedImmediatelyTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISetVehicleSpeedImmediatelyType> Pack(FlatBufferBuilder builder, ISetVehicleSpeedImmediatelyTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetVehicleSpeedImmediatelyType(builder, _o.Type);
	}
}
