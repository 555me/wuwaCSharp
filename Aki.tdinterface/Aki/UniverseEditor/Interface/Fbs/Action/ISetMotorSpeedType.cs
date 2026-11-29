using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetMotorSpeedType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorSpeedType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorSpeedType.TargetSpeed;
			}
			return (EMotorSpeedType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetMotorSpeedType GetRootAsISetMotorSpeedType(ByteBuffer _bb)
	{
		return GetRootAsISetMotorSpeedType(_bb, default);
	}

	public static ISetMotorSpeedType GetRootAsISetMotorSpeedType(ByteBuffer _bb, ISetMotorSpeedType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetMotorSpeedType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetMotorSpeedType> CreateISetMotorSpeedType(FlatBufferBuilder builder, EMotorSpeedType Type = EMotorSpeedType.TargetSpeed)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISetMotorSpeedType(builder);
	}

	public static void StartISetMotorSpeedType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorSpeedType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISetMotorSpeedType> EndISetMotorSpeedType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetMotorSpeedType>(builder.EndTable());
	}

	public ISetMotorSpeedTypeT UnPack()
	{
		ISetMotorSpeedTypeT setMotorSpeedTypeT = new ISetMotorSpeedTypeT();
		UnPackTo(setMotorSpeedTypeT);
		return setMotorSpeedTypeT;
	}

	public void UnPackTo(ISetMotorSpeedTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISetMotorSpeedType> Pack(FlatBufferBuilder builder, ISetMotorSpeedTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetMotorSpeedType(builder, _o.Type);
	}
}
