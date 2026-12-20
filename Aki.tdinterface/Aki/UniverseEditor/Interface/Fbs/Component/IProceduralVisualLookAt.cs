using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IProceduralVisualLookAt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProceduralVisualType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProceduralVisualType.LookAt;
			}
			return (EProceduralVisualType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TLookAtTarget TargetType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TLookAtTarget.NONE;
			}
			return (TLookAtTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string RotateNode
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float MaxAngleSpeed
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

	public ELookAtRotateMode RotateMode
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return ELookAtRotateMode.KeepInitialPitchRoll;
			}
			return (ELookAtRotateMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EWorldAxisType ForwardDirection
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return EWorldAxisType.PositiveX;
			}
			return (EWorldAxisType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ELookAtInvalidProcess InvalidProcess
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return ELookAtInvalidProcess.Reset;
			}
			return (ELookAtInvalidProcess)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IProceduralVisualLookAt GetRootAsIProceduralVisualLookAt(ByteBuffer _bb)
	{
		return GetRootAsIProceduralVisualLookAt(_bb, default);
	}

	public static IProceduralVisualLookAt GetRootAsIProceduralVisualLookAt(ByteBuffer _bb, IProceduralVisualLookAt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProceduralVisualLookAt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILookAtTargetEntity TargetAsILookAtTargetEntity()
	{
		return this.Target<ILookAtTargetEntity>().Value;
	}

	public ILookAtTargetPlayer TargetAsILookAtTargetPlayer()
	{
		return this.Target<ILookAtTargetPlayer>().Value;
	}
}
