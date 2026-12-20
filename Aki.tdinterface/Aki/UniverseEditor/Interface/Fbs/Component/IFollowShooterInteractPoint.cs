using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowShooterInteractPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return (EExploreSkillInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IThrowFollowShooterInteractConfig? ThrowInteractConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IThrowFollowShooterInteractConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IFollowShooterInteractPoint GetRootAsIFollowShooterInteractPoint(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterInteractPoint(_bb, default);
	}

	public static IFollowShooterInteractPoint GetRootAsIFollowShooterInteractPoint(ByteBuffer _bb, IFollowShooterInteractPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterInteractPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
