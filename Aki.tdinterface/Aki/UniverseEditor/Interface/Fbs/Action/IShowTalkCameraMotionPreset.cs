using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowTalkCameraMotionPreset : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowTalkCameraMotionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowTalkCameraMotionType.Preset;
			}
			return (EShowTalkCameraMotionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Sequence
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

	public IFlowCameraShake? CamShake
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowCameraShake).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IShowTalkCameraMotionPreset GetRootAsIShowTalkCameraMotionPreset(ByteBuffer _bb)
	{
		return GetRootAsIShowTalkCameraMotionPreset(_bb, default);
	}

	public static IShowTalkCameraMotionPreset GetRootAsIShowTalkCameraMotionPreset(ByteBuffer _bb, IShowTalkCameraMotionPreset obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTalkCameraMotionPreset __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
