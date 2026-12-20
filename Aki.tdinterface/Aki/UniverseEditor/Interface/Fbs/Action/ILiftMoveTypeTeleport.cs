using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiftMoveTypeTeleport : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiftMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiftMoveType.Default;
			}
			return (ELiftMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float StartTeleportOffsetDistance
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

	public float EndTeleportOffsetDistance
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool SendTeleportEvent
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float TeleportStartEventOffsetDistance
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

	public static ILiftMoveTypeTeleport GetRootAsILiftMoveTypeTeleport(ByteBuffer _bb)
	{
		return GetRootAsILiftMoveTypeTeleport(_bb, default);
	}

	public static ILiftMoveTypeTeleport GetRootAsILiftMoveTypeTeleport(ByteBuffer _bb, ILiftMoveTypeTeleport obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiftMoveTypeTeleport __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
