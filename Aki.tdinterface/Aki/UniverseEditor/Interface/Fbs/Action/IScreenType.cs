using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IScreenType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EScreenType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EScreenType.Main;
			}
			return (EScreenType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IScreenType GetRootAsIScreenType(ByteBuffer _bb)
	{
		return GetRootAsIScreenType(_bb, default);
	}

	public static IScreenType GetRootAsIScreenType(ByteBuffer _bb, IScreenType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IScreenType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IScreenType> CreateIScreenType(FlatBufferBuilder builder, EScreenType Type = EScreenType.Main)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIScreenType(builder);
	}

	public static void StartIScreenType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EScreenType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IScreenType> EndIScreenType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IScreenType>(builder.EndTable());
	}

	public IScreenTypeT UnPack()
	{
		IScreenTypeT screenTypeT = new IScreenTypeT();
		UnPackTo(screenTypeT);
		return screenTypeT;
	}

	public void UnPackTo(IScreenTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IScreenType> Pack(FlatBufferBuilder builder, IScreenTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIScreenType(builder, _o.Type);
	}
}
