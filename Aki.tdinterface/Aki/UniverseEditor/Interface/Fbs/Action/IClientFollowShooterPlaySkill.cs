using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientFollowShooterPlaySkill : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientFollowShooterLeisureInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientFollowShooterLeisureInteractType.PlayAnimation;
			}
			return (EClientFollowShooterLeisureInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SkillId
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

	public static IClientFollowShooterPlaySkill GetRootAsIClientFollowShooterPlaySkill(ByteBuffer _bb)
	{
		return GetRootAsIClientFollowShooterPlaySkill(_bb, default);
	}

	public static IClientFollowShooterPlaySkill GetRootAsIClientFollowShooterPlaySkill(ByteBuffer _bb, IClientFollowShooterPlaySkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientFollowShooterPlaySkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
