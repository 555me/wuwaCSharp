using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISlideConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESportStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESportStateType.Slide;
			}
			return (ESportStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SlideId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISlideConfig GetRootAsISlideConfig(ByteBuffer _bb)
	{
		return GetRootAsISlideConfig(_bb, default);
	}

	public static ISlideConfig GetRootAsISlideConfig(ByteBuffer _bb, ISlideConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISlideConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISlideConfig> CreateISlideConfig(FlatBufferBuilder builder, ESportStateType Type = ESportStateType.Slide, int SlideId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSlideId(builder, SlideId);
		AddType(builder, Type);
		return EndISlideConfig(builder);
	}

	public static void StartISlideConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESportStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSlideId(FlatBufferBuilder builder, int slideId)
	{
		builder.AddInt(1, slideId, 0);
	}

	public static Offset<ISlideConfig> EndISlideConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISlideConfig>(builder.EndTable());
	}

	public ISlideConfigT UnPack()
	{
		ISlideConfigT slideConfigT = new ISlideConfigT();
		UnPackTo(slideConfigT);
		return slideConfigT;
	}

	public void UnPackTo(ISlideConfigT _o)
	{
		_o.Type = Type;
		_o.SlideId = SlideId;
	}

	public static Offset<ISlideConfig> Pack(FlatBufferBuilder builder, ISlideConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISlideConfig(builder, _o.Type, _o.SlideId);
	}
}
