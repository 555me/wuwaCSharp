using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICurrentVehicle : IFlatbufferObject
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

	public static ICurrentVehicle GetRootAsICurrentVehicle(ByteBuffer _bb)
	{
		return GetRootAsICurrentVehicle(_bb, default);
	}

	public static ICurrentVehicle GetRootAsICurrentVehicle(ByteBuffer _bb, ICurrentVehicle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICurrentVehicle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICurrentVehicle> CreateICurrentVehicle(FlatBufferBuilder builder, ETargetVehicle Type = ETargetVehicle.Current)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICurrentVehicle(builder);
	}

	public static void StartICurrentVehicle(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetVehicle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICurrentVehicle> EndICurrentVehicle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICurrentVehicle>(builder.EndTable());
	}

	public ICurrentVehicleT UnPack()
	{
		ICurrentVehicleT currentVehicleT = new ICurrentVehicleT();
		UnPackTo(currentVehicleT);
		return currentVehicleT;
	}

	public void UnPackTo(ICurrentVehicleT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICurrentVehicle> Pack(FlatBufferBuilder builder, ICurrentVehicleT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICurrentVehicle(builder, _o.Type);
	}
}
