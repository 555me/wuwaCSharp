using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ISetUnopenedAreaPullback : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsOpen
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetUnopenedAreaPullback GetRootAsISetUnopenedAreaPullback(ByteBuffer _bb)
	{
		return GetRootAsISetUnopenedAreaPullback(_bb, default);
	}

	public static ISetUnopenedAreaPullback GetRootAsISetUnopenedAreaPullback(ByteBuffer _bb, ISetUnopenedAreaPullback obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetUnopenedAreaPullback __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetUnopenedAreaPullback> CreateISetUnopenedAreaPullback(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, bool IsOpen = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsOpen(builder, IsOpen);
		AddType(builder, Type);
		return EndISetUnopenedAreaPullback(builder);
	}

	public static void StartISetUnopenedAreaPullback(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsOpen(FlatBufferBuilder builder, bool isOpen)
	{
		builder.AddBool(1, isOpen, false);
	}

	public static Offset<ISetUnopenedAreaPullback> EndISetUnopenedAreaPullback(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetUnopenedAreaPullback>(builder.EndTable());
	}

	public ISetUnopenedAreaPullbackT UnPack()
	{
		ISetUnopenedAreaPullbackT setUnopenedAreaPullbackT = new ISetUnopenedAreaPullbackT();
		UnPackTo(setUnopenedAreaPullbackT);
		return setUnopenedAreaPullbackT;
	}

	public void UnPackTo(ISetUnopenedAreaPullbackT _o)
	{
		_o.Type = Type;
		_o.IsOpen = IsOpen;
	}

	public static Offset<ISetUnopenedAreaPullback> Pack(FlatBufferBuilder builder, ISetUnopenedAreaPullbackT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetUnopenedAreaPullback(builder, _o.Type, _o.IsOpen);
	}
}
