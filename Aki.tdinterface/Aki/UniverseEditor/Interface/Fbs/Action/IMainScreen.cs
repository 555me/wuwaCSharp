using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMainScreen : IFlatbufferObject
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

	public static IMainScreen GetRootAsIMainScreen(ByteBuffer _bb)
	{
		return GetRootAsIMainScreen(_bb, default);
	}

	public static IMainScreen GetRootAsIMainScreen(ByteBuffer _bb, IMainScreen obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMainScreen __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMainScreen> CreateIMainScreen(FlatBufferBuilder builder, EScreenType Type = EScreenType.Main)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMainScreen(builder);
	}

	public static void StartIMainScreen(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EScreenType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMainScreen> EndIMainScreen(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMainScreen>(builder.EndTable());
	}

	public IMainScreenT UnPack()
	{
		IMainScreenT mainScreenT = new IMainScreenT();
		UnPackTo(mainScreenT);
		return mainScreenT;
	}

	public void UnPackTo(IMainScreenT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMainScreen> Pack(FlatBufferBuilder builder, IMainScreenT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMainScreen(builder, _o.Type);
	}
}
