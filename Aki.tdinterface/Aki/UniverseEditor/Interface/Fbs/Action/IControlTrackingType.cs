using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IControlTrackingType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EControlTrackingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EControlTrackingType.Self;
			}
			return (EControlTrackingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IControlTrackingType GetRootAsIControlTrackingType(ByteBuffer _bb)
	{
		return GetRootAsIControlTrackingType(_bb, default);
	}

	public static IControlTrackingType GetRootAsIControlTrackingType(ByteBuffer _bb, IControlTrackingType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IControlTrackingType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IControlTrackingType> CreateIControlTrackingType(FlatBufferBuilder builder, EControlTrackingType Type = EControlTrackingType.Self)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIControlTrackingType(builder);
	}

	public static void StartIControlTrackingType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EControlTrackingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IControlTrackingType> EndIControlTrackingType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IControlTrackingType>(builder.EndTable());
	}

	public IControlTrackingTypeT UnPack()
	{
		IControlTrackingTypeT controlTrackingTypeT = new IControlTrackingTypeT();
		UnPackTo(controlTrackingTypeT);
		return controlTrackingTypeT;
	}

	public void UnPackTo(IControlTrackingTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IControlTrackingType> Pack(FlatBufferBuilder builder, IControlTrackingTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIControlTrackingType(builder, _o.Type);
	}
}
