using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableSectionalSkillOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESkillOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESkillOperationType.Enable;
			}
			return (ESkillOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDisplayModeInSkillOp DisplayMode
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDisplayModeInSkillOp.Ashen;
			}
			return (EDisplayModeInSkillOp)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IDisableExploreSkill? DisableExploreSkill
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IDisableExploreSkill).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool DisableSkillWheel
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IDisableBattleSkillOptions? DisableBattleSkill
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IDisableBattleSkillOptions).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool DisableSwitchRole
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

	public ETeamDisplayModeInSkillOp TeamDisplayMode
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return ETeamDisplayModeInSkillOp.Normal;
			}
			return (ETeamDisplayModeInSkillOp)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IDisableSectionalSkillOperation GetRootAsIDisableSectionalSkillOperation(ByteBuffer _bb)
	{
		return GetRootAsIDisableSectionalSkillOperation(_bb, default);
	}

	public static IDisableSectionalSkillOperation GetRootAsIDisableSectionalSkillOperation(ByteBuffer _bb, IDisableSectionalSkillOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableSectionalSkillOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
