using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExploreConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreStateType.TeleControl;
			}
			return (EExploreStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExploreConfig GetRootAsIExploreConfig(ByteBuffer _bb)
	{
		return GetRootAsIExploreConfig(_bb, default);
	}

	public static IExploreConfig GetRootAsIExploreConfig(ByteBuffer _bb, IExploreConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IExploreConfig> CreateIExploreConfig(FlatBufferBuilder builder, EExploreStateType Type = EExploreStateType.TeleControl)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIExploreConfig(builder);
	}

	public static void StartIExploreConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IExploreConfig> EndIExploreConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExploreConfig>(builder.EndTable());
	}

	public IExploreConfigT UnPack()
	{
		IExploreConfigT exploreConfigT = new IExploreConfigT();
		UnPackTo(exploreConfigT);
		return exploreConfigT;
	}

	public void UnPackTo(IExploreConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IExploreConfig> Pack(FlatBufferBuilder builder, IExploreConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIExploreConfig(builder, _o.Type);
	}
}
