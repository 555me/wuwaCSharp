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
}
