using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITrafficBulletLogic : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECustomBulletLogic Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECustomBulletLogic.TrafficBullet;
			}
			return (ECustomBulletLogic)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float MinSpeed
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static ITrafficBulletLogic GetRootAsITrafficBulletLogic(ByteBuffer _bb)
	{
		return GetRootAsITrafficBulletLogic(_bb, default);
	}

	public static ITrafficBulletLogic GetRootAsITrafficBulletLogic(ByteBuffer _bb, ITrafficBulletLogic obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrafficBulletLogic __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
