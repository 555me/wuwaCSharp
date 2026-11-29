using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHideHighlightExploreSkillIconTargetConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SkillType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ItemId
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

	public static IHideHighlightExploreSkillIconTargetConfig GetRootAsIHideHighlightExploreSkillIconTargetConfig(ByteBuffer _bb)
	{
		return GetRootAsIHideHighlightExploreSkillIconTargetConfig(_bb, default);
	}

	public static IHideHighlightExploreSkillIconTargetConfig GetRootAsIHideHighlightExploreSkillIconTargetConfig(ByteBuffer _bb, IHideHighlightExploreSkillIconTargetConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHideHighlightExploreSkillIconTargetConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHideHighlightExploreSkillIconTargetConfig> CreateIHideHighlightExploreSkillIconTargetConfig(FlatBufferBuilder builder, int SkillType = 0, int ItemId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddItemId(builder, ItemId);
		AddSkillType(builder, SkillType);
		AddNullMask(builder, NullMask);
		return EndIHideHighlightExploreSkillIconTargetConfig(builder);
	}

	public static void StartIHideHighlightExploreSkillIconTargetConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddSkillType(FlatBufferBuilder builder, int skillType)
	{
		builder.AddInt(0, skillType, 0);
	}

	public static void AddItemId(FlatBufferBuilder builder, int itemId)
	{
		builder.AddInt(1, itemId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IHideHighlightExploreSkillIconTargetConfig> EndIHideHighlightExploreSkillIconTargetConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHideHighlightExploreSkillIconTargetConfig>(builder.EndTable());
	}

	public IHideHighlightExploreSkillIconTargetConfigT UnPack()
	{
		IHideHighlightExploreSkillIconTargetConfigT hideHighlightExploreSkillIconTargetConfigT = new IHideHighlightExploreSkillIconTargetConfigT();
		UnPackTo(hideHighlightExploreSkillIconTargetConfigT);
		return hideHighlightExploreSkillIconTargetConfigT;
	}

	public void UnPackTo(IHideHighlightExploreSkillIconTargetConfigT _o)
	{
		_o.SkillType = SkillType;
		_o.ItemId = ItemId;
		_o.NullMask = NullMask;
	}

	public static Offset<IHideHighlightExploreSkillIconTargetConfig> Pack(FlatBufferBuilder builder, IHideHighlightExploreSkillIconTargetConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHideHighlightExploreSkillIconTargetConfig(builder, _o.SkillType, _o.ItemId, _o.NullMask);
	}
}
