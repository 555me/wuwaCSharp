using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnterOrbitalCameraControlByMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnterOrbitalCameraType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnterOrbitalCameraType.ControlByMove;
			}
			return (EEnterOrbitalCameraType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string LevelSequence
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

	public float BlendInTime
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

	public float BlendOutTime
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

	public int BegEntity
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EndEntity
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IEnterOrbitalCameraControlByMove GetRootAsIEnterOrbitalCameraControlByMove(ByteBuffer _bb)
	{
		return GetRootAsIEnterOrbitalCameraControlByMove(_bb, default);
	}

	public static IEnterOrbitalCameraControlByMove GetRootAsIEnterOrbitalCameraControlByMove(ByteBuffer _bb, IEnterOrbitalCameraControlByMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterOrbitalCameraControlByMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
