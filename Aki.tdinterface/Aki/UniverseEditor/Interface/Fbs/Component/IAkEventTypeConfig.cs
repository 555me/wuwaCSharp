using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAkEventTypeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAkEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAkEventType.Point;
			}
			return (EAkEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAkEventTypeConfig GetRootAsIAkEventTypeConfig(ByteBuffer _bb)
	{
		return GetRootAsIAkEventTypeConfig(_bb, default);
	}

	public static IAkEventTypeConfig GetRootAsIAkEventTypeConfig(ByteBuffer _bb, IAkEventTypeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAkEventTypeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAkEventTypeConfig> CreateIAkEventTypeConfig(FlatBufferBuilder builder, EAkEventType Type = EAkEventType.Point)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAkEventTypeConfig(builder);
	}

	public static void StartIAkEventTypeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAkEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAkEventTypeConfig> EndIAkEventTypeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAkEventTypeConfig>(builder.EndTable());
	}

	public IAkEventTypeConfigT UnPack()
	{
		IAkEventTypeConfigT akEventTypeConfigT = new IAkEventTypeConfigT();
		UnPackTo(akEventTypeConfigT);
		return akEventTypeConfigT;
	}

	public void UnPackTo(IAkEventTypeConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAkEventTypeConfig> Pack(FlatBufferBuilder builder, IAkEventTypeConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAkEventTypeConfig(builder, _o.Type);
	}
}
