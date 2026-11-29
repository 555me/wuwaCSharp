using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IToggleHighlightExploreUi : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHighlightExploreSkillIconType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHighlightExploreSkillIconType.Show;
			}
			return (EHighlightExploreSkillIconType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EHighlightType HighlightType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EHighlightType.CommonWhite;
			}
			return (EHighlightType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IToggleHighlightExploreUi GetRootAsIToggleHighlightExploreUi(ByteBuffer _bb)
	{
		return GetRootAsIToggleHighlightExploreUi(_bb, default);
	}

	public static IToggleHighlightExploreUi GetRootAsIToggleHighlightExploreUi(ByteBuffer _bb, IToggleHighlightExploreUi obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IToggleHighlightExploreUi __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IToggleHighlightExploreUi> CreateIToggleHighlightExploreUi(FlatBufferBuilder builder, EHighlightExploreSkillIconType Type = EHighlightExploreSkillIconType.Show, EHighlightType HighlightType = EHighlightType.CommonWhite, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddHighlightType(builder, HighlightType);
		AddType(builder, Type);
		return EndIToggleHighlightExploreUi(builder);
	}

	public static void StartIToggleHighlightExploreUi(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EHighlightExploreSkillIconType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHighlightType(FlatBufferBuilder builder, EHighlightType highlightType)
	{
		builder.AddByte(1, (byte)highlightType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IToggleHighlightExploreUi> EndIToggleHighlightExploreUi(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IToggleHighlightExploreUi>(builder.EndTable());
	}

	public IToggleHighlightExploreUiT UnPack()
	{
		IToggleHighlightExploreUiT toggleHighlightExploreUiT = new IToggleHighlightExploreUiT();
		UnPackTo(toggleHighlightExploreUiT);
		return toggleHighlightExploreUiT;
	}

	public void UnPackTo(IToggleHighlightExploreUiT _o)
	{
		_o.Type = Type;
		_o.HighlightType = HighlightType;
		_o.NullMask = NullMask;
	}

	public static Offset<IToggleHighlightExploreUi> Pack(FlatBufferBuilder builder, IToggleHighlightExploreUiT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIToggleHighlightExploreUi(builder, _o.Type, _o.HighlightType, _o.NullMask);
	}
}
