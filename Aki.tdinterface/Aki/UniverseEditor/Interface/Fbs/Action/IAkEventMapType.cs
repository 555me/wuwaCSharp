using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAkEventMapType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAkEventMap Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAkEventMap.PlayMapMusic;
			}
			return (EAkEventMap)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAkEventMapType GetRootAsIAkEventMapType(ByteBuffer _bb)
	{
		return GetRootAsIAkEventMapType(_bb, default);
	}

	public static IAkEventMapType GetRootAsIAkEventMapType(ByteBuffer _bb, IAkEventMapType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAkEventMapType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAkEventMapType> CreateIAkEventMapType(FlatBufferBuilder builder, EAkEventMap Type = EAkEventMap.PlayMapMusic)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAkEventMapType(builder);
	}

	public static void StartIAkEventMapType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAkEventMap type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAkEventMapType> EndIAkEventMapType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAkEventMapType>(builder.EndTable());
	}

	public IAkEventMapTypeT UnPack()
	{
		IAkEventMapTypeT akEventMapTypeT = new IAkEventMapTypeT();
		UnPackTo(akEventMapTypeT);
		return akEventMapTypeT;
	}

	public void UnPackTo(IAkEventMapTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAkEventMapType> Pack(FlatBufferBuilder builder, IAkEventMapTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAkEventMapType(builder, _o.Type);
	}
}
