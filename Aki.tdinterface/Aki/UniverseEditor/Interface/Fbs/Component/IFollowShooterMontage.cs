using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowShooterMontage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowShooterMontageType Name
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowShooterMontageType.Born;
			}
			return (EFollowShooterMontageType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Path
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static IFollowShooterMontage GetRootAsIFollowShooterMontage(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterMontage(_bb, default);
	}

	public static IFollowShooterMontage GetRootAsIFollowShooterMontage(ByteBuffer _bb, IFollowShooterMontage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterMontage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
