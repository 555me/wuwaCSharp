using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetSkillBtnEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESkillButtonType SkillBtnType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESkillButtonType.None;
			}
			return (ESkillButtonType)__p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public IMusicBattleBtnEffect? SkillBtnEffectData
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMusicBattleBtnEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Time
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static ISetSkillBtnEffect GetRootAsISetSkillBtnEffect(ByteBuffer _bb)
	{
		return GetRootAsISetSkillBtnEffect(_bb, default);
	}

	public static ISetSkillBtnEffect GetRootAsISetSkillBtnEffect(ByteBuffer _bb, ISetSkillBtnEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetSkillBtnEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
