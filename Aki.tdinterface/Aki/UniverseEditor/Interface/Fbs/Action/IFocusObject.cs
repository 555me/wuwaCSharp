using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFocusObject : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IFocusObjectRotationConfig? RotationConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IFocusObjectRotationConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IFocusObjectCameraConfig? CameraConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IFocusObjectCameraConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LeaveIndex
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFocusObject GetRootAsIFocusObject(ByteBuffer _bb)
	{
		return GetRootAsIFocusObject(_bb, default);
	}

	public static IFocusObject GetRootAsIFocusObject(ByteBuffer _bb, IFocusObject obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFocusObject __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
