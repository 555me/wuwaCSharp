using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicPortal : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPortalType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPortalType.Static;
			}
			return (EPortalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPortalModel PortalModel
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPortalRenderConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IDynamicPortal GetRootAsIDynamicPortal(ByteBuffer _bb)
	{
		return GetRootAsIDynamicPortal(_bb, default);
	}

	public static IDynamicPortal GetRootAsIDynamicPortal(ByteBuffer _bb, IDynamicPortal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicPortal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
