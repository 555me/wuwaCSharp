using Aki.UniverseEditor.Interface.Fbs.Physics;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPhysicsConstraintComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string EffectPath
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

	public TPhysicsAttachTarget AttachTargetType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TPhysicsAttachTarget.NONE;
			}
			return (TPhysicsAttachTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPhysicsAngularLimit? AngularLimit
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IPhysicsAngularLimit).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float DampingCoefficient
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

	public static IPhysicsConstraintComponent GetRootAsIPhysicsConstraintComponent(ByteBuffer _bb)
	{
		return GetRootAsIPhysicsConstraintComponent(_bb, default);
	}

	public static IPhysicsConstraintComponent GetRootAsIPhysicsConstraintComponent(ByteBuffer _bb, IPhysicsConstraintComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhysicsConstraintComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? AttachTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorAttachTarget AttachTargetAsIActorAttachTarget()
	{
		return this.AttachTarget<IActorAttachTarget>().Value;
	}

	public IEntityAttachTarget AttachTargetAsIEntityAttachTarget()
	{
		return this.AttachTarget<IEntityAttachTarget>().Value;
	}

	public IPointAttachTarget AttachTargetAsIPointAttachTarget()
	{
		return this.AttachTarget<IPointAttachTarget>().Value;
	}

	public IDynamicAttachTarget AttachTargetAsIDynamicAttachTarget()
	{
		return this.AttachTarget<IDynamicAttachTarget>().Value;
	}

	public IPlayerAttachTarget AttachTargetAsIPlayerAttachTarget()
	{
		return this.AttachTarget<IPlayerAttachTarget>().Value;
	}
}
