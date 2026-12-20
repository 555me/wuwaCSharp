using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMechHookInteractConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TMechHookInteractType InteractTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TMechHookInteractType.NONE;
			}
			return (TMechHookInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMechHookAcceleration? MechHookAcceleration
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMechHookAcceleration).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IInteractSectorRange? SectorRange
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IInteractSectorRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Radius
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

	public float NonInteractiveInnerRadius
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMechHookInteractConfig GetRootAsIMechHookInteractConfig(ByteBuffer _bb)
	{
		return GetRootAsIMechHookInteractConfig(_bb, default);
	}

	public static IMechHookInteractConfig GetRootAsIMechHookInteractConfig(ByteBuffer _bb, IMechHookInteractConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechHookInteractConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InteractType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMechBurrowHookInteract InteractTypeAsIMechBurrowHookInteract()
	{
		return this.InteractType<IMechBurrowHookInteract>().Value;
	}

	public IMechFixedPointHookInteract InteractTypeAsIMechFixedPointHookInteract()
	{
		return this.InteractType<IMechFixedPointHookInteract>().Value;
	}

	public IMechPullHookInteract InteractTypeAsIMechPullHookInteract()
	{
		return this.InteractType<IMechPullHookInteract>().Value;
	}
}
