using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitLogicChangeTargetState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHitLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHitLogicType.ChangeNextState;
			}
			return (EHitLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetBulletHitConfigsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OtherBulletsHitConfigLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IHitLogicChangeTargetState GetRootAsIHitLogicChangeTargetState(ByteBuffer _bb)
	{
		return GetRootAsIHitLogicChangeTargetState(_bb, default);
	}

	public static IHitLogicChangeTargetState GetRootAsIHitLogicChangeTargetState(ByteBuffer _bb, IHitLogicChangeTargetState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitLogicChangeTargetState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IConditionHitConfigWithBullet? TargetBulletHitConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionHitConfigWithBullet).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IConditionHitConfig? OtherBulletsHitConfig(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionHitConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
