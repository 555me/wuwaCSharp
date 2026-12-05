using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHideHighlightExploreSkillIcon : IFlatbufferObject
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

	public IHideHighlightExploreSkillIconTargetConfig? TargetConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IHideHighlightExploreSkillIconTargetConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IHideHighlightExploreSkillIcon GetRootAsIHideHighlightExploreSkillIcon(ByteBuffer _bb)
	{
		return GetRootAsIHideHighlightExploreSkillIcon(_bb, default);
	}

	public static IHideHighlightExploreSkillIcon GetRootAsIHideHighlightExploreSkillIcon(ByteBuffer _bb, IHideHighlightExploreSkillIcon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHideHighlightExploreSkillIcon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHideHighlightExploreSkillIcon> CreateIHideHighlightExploreSkillIcon(FlatBufferBuilder builder, EHighlightExploreSkillIconType Type = EHighlightExploreSkillIconType.Show, EHighlightType HighlightType = EHighlightType.CommonWhite, Offset<IHideHighlightExploreSkillIconTargetConfig> TargetConfigOffset = default(Offset<IHideHighlightExploreSkillIconTargetConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTargetConfig(builder, TargetConfigOffset);
		AddNullMask(builder, NullMask);
		AddHighlightType(builder, HighlightType);
		AddType(builder, Type);
		return EndIHideHighlightExploreSkillIcon(builder);
	}

	public static void StartIHideHighlightExploreSkillIcon(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EHighlightExploreSkillIconType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHighlightType(FlatBufferBuilder builder, EHighlightType highlightType)
	{
		builder.AddByte(1, (byte)highlightType, (byte)0);
	}

	public static void AddTargetConfig(FlatBufferBuilder builder, Offset<IHideHighlightExploreSkillIconTargetConfig> targetConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, targetConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IHideHighlightExploreSkillIcon> EndIHideHighlightExploreSkillIcon(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHideHighlightExploreSkillIcon>(builder.EndTable());
	}

	public IHideHighlightExploreSkillIconT UnPack()
	{
		IHideHighlightExploreSkillIconT hideHighlightExploreSkillIconT = new IHideHighlightExploreSkillIconT();
		UnPackTo(hideHighlightExploreSkillIconT);
		return hideHighlightExploreSkillIconT;
	}

	public void UnPackTo(IHideHighlightExploreSkillIconT _o)
	{
		_o.Type = Type;
		_o.HighlightType = HighlightType;
		_o.TargetConfig = (TargetConfig.HasValue ? TargetConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IHideHighlightExploreSkillIcon> Pack(FlatBufferBuilder builder, IHideHighlightExploreSkillIconT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IHideHighlightExploreSkillIconTargetConfig> targetConfigOffset = ((_o.TargetConfig == null) ? default(Offset<IHideHighlightExploreSkillIconTargetConfig>) : IHideHighlightExploreSkillIconTargetConfig.Pack(builder, _o.TargetConfig));
		return CreateIHideHighlightExploreSkillIcon(builder, _o.Type, _o.HighlightType, targetConfigOffset, _o.NullMask);
	}
}
