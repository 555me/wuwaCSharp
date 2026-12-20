using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEntitySplineMoveTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineMoveTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineMoveTargetType.Entity;
			}
			return (ESplineMoveTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TMoveDriveMode MoveDriveModeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TMoveDriveMode.NONE;
			}
			return (TMoveDriveMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IEntitySplineMoveTarget GetRootAsIEntitySplineMoveTarget(ByteBuffer _bb)
	{
		return GetRootAsIEntitySplineMoveTarget(_bb, default);
	}

	public static IEntitySplineMoveTarget GetRootAsIEntitySplineMoveTarget(ByteBuffer _bb, IEntitySplineMoveTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntitySplineMoveTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveDriveMode<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInputDrivenMoveDriveMode MoveDriveModeAsIInputDrivenMoveDriveMode()
	{
		return this.MoveDriveMode<IInputDrivenMoveDriveMode>().Value;
	}

	public IPositionDrivenMoveDriveMode MoveDriveModeAsIPositionDrivenMoveDriveMode()
	{
		return this.MoveDriveMode<IPositionDrivenMoveDriveMode>().Value;
	}
}
