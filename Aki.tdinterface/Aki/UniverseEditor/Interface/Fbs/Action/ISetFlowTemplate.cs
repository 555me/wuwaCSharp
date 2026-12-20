using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetFlowTemplate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool _Folded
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

	public IFlowTemplateMode? TemplateMode
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowTemplateMode).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPosAndRot? TargetPos
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPosAndRot).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISetCameraAnim? CameraAnim
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISetCameraAnim).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? CameraOffset
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? CameraRotate
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICameraPosAndRot? CameraPosAndRot
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraPosAndRot).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICameraSetting? CameraSetting
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraSetting).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TShowTalkCameraMotion CameraMotionType
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return TShowTalkCameraMotion.NONE;
			}
			return (TShowTalkCameraMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IFlowTemplateBlurTransitionEffect? TransitionEffect
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowTemplateBlurTransitionEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ActorIndexArrayLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int InitialLookAtArrayLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ActorVisibilityArrayLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(32);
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
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetFlowTemplate GetRootAsISetFlowTemplate(ByteBuffer _bb)
	{
		return GetRootAsISetFlowTemplate(_bb, default);
	}

	public static ISetFlowTemplate GetRootAsISetFlowTemplate(ByteBuffer _bb, ISetFlowTemplate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetFlowTemplate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CameraMotion<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IShowTalkCameraMotionPreset CameraMotionAsIShowTalkCameraMotionPreset()
	{
		return this.CameraMotion<IShowTalkCameraMotionPreset>().Value;
	}

	public IShowTalkCameraMotionTween CameraMotionAsIShowTalkCameraMotionTween()
	{
		return this.CameraMotion<IShowTalkCameraMotionTween>().Value;
	}

	public IShowTalkCameraMotionTweenFromCurrent CameraMotionAsIShowTalkCameraMotionTweenFromCurrent()
	{
		return this.CameraMotion<IShowTalkCameraMotionTweenFromCurrent>().Value;
	}

	public IFlowActorIndexData? ActorIndexArray(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(IFlowActorIndexData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IFlowTemplateInitialLookAt? InitialLookAtArray(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(IFlowTemplateInitialLookAt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActorVisibility? ActorVisibilityArray(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(IActorVisibility).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
