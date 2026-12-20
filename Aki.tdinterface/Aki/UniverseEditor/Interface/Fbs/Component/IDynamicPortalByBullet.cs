using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicPortalByBullet : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDynamicPortalCreateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDynamicPortalCreateType.Bullet;
			}
			return (EDynamicPortalCreateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IDynamicPortalConfig? PortalA
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDynamicPortalConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDynamicPortalConfig? PortalB
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IDynamicPortalConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EPortalModel InitOpenPortal
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EPortalModel.A;
			}
			return (EPortalModel)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPortalRenderConfig? RenderConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IPortalRenderConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDynamicBulletConfig? TypeA
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IDynamicBulletConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDynamicBulletConfig? TypeB
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IDynamicBulletConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IDynamicPortalByBullet GetRootAsIDynamicPortalByBullet(ByteBuffer _bb)
	{
		return GetRootAsIDynamicPortalByBullet(_bb, default);
	}

	public static IDynamicPortalByBullet GetRootAsIDynamicPortalByBullet(ByteBuffer _bb, IDynamicPortalByBullet obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicPortalByBullet __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
