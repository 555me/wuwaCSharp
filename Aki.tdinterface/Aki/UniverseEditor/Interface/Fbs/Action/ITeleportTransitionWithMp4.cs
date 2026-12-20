using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportTransitionWithMp4 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return (ETeleportTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Mp4Path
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

	public bool IsFadeInScreenAfterTeleport
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ReplayWhenReLogin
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

	public IMp4BackgroundColor? BackgroundColor
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IMp4BackgroundColor).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public EAfterTeleportScreenColor AfterTeleportScreenColor
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return EAfterTeleportScreenColor.Black;
			}
			return (EAfterTeleportScreenColor)__p.bb.Get(num + __p.bb_pos);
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

	public static ITeleportTransitionWithMp4 GetRootAsITeleportTransitionWithMp4(ByteBuffer _bb)
	{
		return GetRootAsITeleportTransitionWithMp4(_bb, default);
	}

	public static ITeleportTransitionWithMp4 GetRootAsITeleportTransitionWithMp4(ByteBuffer _bb, ITeleportTransitionWithMp4 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportTransitionWithMp4 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
