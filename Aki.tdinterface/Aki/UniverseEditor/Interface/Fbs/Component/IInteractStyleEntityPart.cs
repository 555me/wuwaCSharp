using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractStyleEntityPart : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractStyleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractStyleType.Panorama;
			}
			return (EInteractStyleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TInteractEntityPartBind BindType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TInteractEntityPartBind.NONE;
			}
			return (TInteractEntityPartBind)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float ShowAngle
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float TriggerAngle
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static IInteractStyleEntityPart GetRootAsIInteractStyleEntityPart(ByteBuffer _bb)
	{
		return GetRootAsIInteractStyleEntityPart(_bb, default);
	}

	public static IInteractStyleEntityPart GetRootAsIInteractStyleEntityPart(ByteBuffer _bb, IInteractStyleEntityPart obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractStyleEntityPart __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Bind<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInteractEntityPartModelBind BindAsIInteractEntityPartModelBind()
	{
		return this.Bind<IInteractEntityPartModelBind>().Value;
	}

	public IInteractEntityPartPrefabBind BindAsIInteractEntityPartPrefabBind()
	{
		return this.Bind<IInteractEntityPartPrefabBind>().Value;
	}
}
