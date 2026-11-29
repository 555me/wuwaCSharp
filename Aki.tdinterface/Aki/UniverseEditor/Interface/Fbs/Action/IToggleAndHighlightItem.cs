using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IToggleAndHighlightItem : IFlatbufferObject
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

	public int ItemId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkillType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsShowTips
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsSwitchBack
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IToggleAndHighlightItem GetRootAsIToggleAndHighlightItem(ByteBuffer _bb)
	{
		return GetRootAsIToggleAndHighlightItem(_bb, default);
	}

	public static IToggleAndHighlightItem GetRootAsIToggleAndHighlightItem(ByteBuffer _bb, IToggleAndHighlightItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IToggleAndHighlightItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IToggleAndHighlightItem> CreateIToggleAndHighlightItem(FlatBufferBuilder builder, EHighlightExploreSkillIconType Type = EHighlightExploreSkillIconType.Show, EHighlightType HighlightType = EHighlightType.CommonWhite, int ItemId = 0, int SkillType = 0, bool IsShowTips = false, bool IsSwitchBack = false, byte NullMask = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddSkillType(builder, SkillType);
		AddItemId(builder, ItemId);
		AddNullMask(builder, NullMask);
		AddIsSwitchBack(builder, IsSwitchBack);
		AddIsShowTips(builder, IsShowTips);
		AddHighlightType(builder, HighlightType);
		AddType(builder, Type);
		return EndIToggleAndHighlightItem(builder);
	}

	public static void StartIToggleAndHighlightItem(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EHighlightExploreSkillIconType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHighlightType(FlatBufferBuilder builder, EHighlightType highlightType)
	{
		builder.AddByte(1, (byte)highlightType, (byte)0);
	}

	public static void AddItemId(FlatBufferBuilder builder, int itemId)
	{
		builder.AddInt(2, itemId, 0);
	}

	public static void AddSkillType(FlatBufferBuilder builder, int skillType)
	{
		builder.AddInt(3, skillType, 0);
	}

	public static void AddIsShowTips(FlatBufferBuilder builder, bool isShowTips)
	{
		builder.AddBool(4, isShowTips, false);
	}

	public static void AddIsSwitchBack(FlatBufferBuilder builder, bool isSwitchBack)
	{
		builder.AddBool(5, isSwitchBack, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IToggleAndHighlightItem> EndIToggleAndHighlightItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IToggleAndHighlightItem>(builder.EndTable());
	}

	public IToggleAndHighlightItemT UnPack()
	{
		IToggleAndHighlightItemT toggleAndHighlightItemT = new IToggleAndHighlightItemT();
		UnPackTo(toggleAndHighlightItemT);
		return toggleAndHighlightItemT;
	}

	public void UnPackTo(IToggleAndHighlightItemT _o)
	{
		_o.Type = Type;
		_o.HighlightType = HighlightType;
		_o.ItemId = ItemId;
		_o.SkillType = SkillType;
		_o.IsShowTips = IsShowTips;
		_o.IsSwitchBack = IsSwitchBack;
		_o.NullMask = NullMask;
	}

	public static Offset<IToggleAndHighlightItem> Pack(FlatBufferBuilder builder, IToggleAndHighlightItemT _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIToggleAndHighlightItem(builder, _o.Type, _o.HighlightType, _o.ItemId, _o.SkillType, _o.IsShowTips, _o.IsSwitchBack, _o.NullMask);
	}
}
