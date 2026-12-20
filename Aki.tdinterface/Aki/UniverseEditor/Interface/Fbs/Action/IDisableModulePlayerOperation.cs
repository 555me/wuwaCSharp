using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableModulePlayerOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayerOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayerOperationType.EnableAll;
			}
			return (EPlayerOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TMoveOperation MoveOptionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TMoveOperation.NONE;
			}
			return (TMoveOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TSkillOperation SkillOptionType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TSkillOperation.NONE;
			}
			return (TSkillOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCameraOperation CameraOptionType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return TCameraOperation.NONE;
			}
			return (TCameraOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TUiOperation UiOptionType
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return TUiOperation.NONE;
			}
			return (TUiOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TSceneInteractionOperation SceneInteractionOptionType
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return TSceneInteractionOperation.NONE;
			}
			return (TSceneInteractionOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TPlayerAiControl PlayerAiOptionType
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return TPlayerAiControl.NONE;
			}
			return (TPlayerAiControl)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IDisableModulePlayerOperation GetRootAsIDisableModulePlayerOperation(ByteBuffer _bb)
	{
		return GetRootAsIDisableModulePlayerOperation(_bb, default);
	}

	public static IDisableModulePlayerOperation GetRootAsIDisableModulePlayerOperation(ByteBuffer _bb, IDisableModulePlayerOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableModulePlayerOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDisableMoveOperation MoveOptionAsIDisableMoveOperation()
	{
		return this.MoveOption<IDisableMoveOperation>().Value;
	}

	public IEnableMoveOperation MoveOptionAsIEnableMoveOperation()
	{
		return this.MoveOption<IEnableMoveOperation>().Value;
	}

	public TTable? SkillOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDisableSectionalSkillOperation SkillOptionAsIDisableSectionalSkillOperation()
	{
		return this.SkillOption<IDisableSectionalSkillOperation>().Value;
	}

	public IDisableSkillOperation SkillOptionAsIDisableSkillOperation()
	{
		return this.SkillOption<IDisableSkillOperation>().Value;
	}

	public IEnableSkillOperation SkillOptionAsIEnableSkillOperation()
	{
		return this.SkillOption<IEnableSkillOperation>().Value;
	}

	public TTable? CameraOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDisableCameraOperation CameraOptionAsIDisableCameraOperation()
	{
		return this.CameraOption<IDisableCameraOperation>().Value;
	}

	public IEnableCameraOperation CameraOptionAsIEnableCameraOperation()
	{
		return this.CameraOption<IEnableCameraOperation>().Value;
	}

	public IEnableSectionalCameraOperation CameraOptionAsIEnableSectionalCameraOperation()
	{
		return this.CameraOption<IEnableSectionalCameraOperation>().Value;
	}

	public TTable? UiOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDisableUiOperation UiOptionAsIDisableUiOperation()
	{
		return this.UiOption<IDisableUiOperation>().Value;
	}

	public IEnableSectionalUi UiOptionAsIEnableSectionalUi()
	{
		return this.UiOption<IEnableSectionalUi>().Value;
	}

	public IEnableUiOperation UiOptionAsIEnableUiOperation()
	{
		return this.UiOption<IEnableUiOperation>().Value;
	}

	public TTable? SceneInteractionOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDisableSceneInteractionOperation SceneInteractionOptionAsIDisableSceneInteractionOperation()
	{
		return this.SceneInteractionOption<IDisableSceneInteractionOperation>().Value;
	}

	public IEnableSceneInteractionOperation SceneInteractionOptionAsIEnableSceneInteractionOperation()
	{
		return this.SceneInteractionOption<IEnableSceneInteractionOperation>().Value;
	}

	public TTable? PlayerAiOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDisablePlayerAiControl PlayerAiOptionAsIDisablePlayerAiControl()
	{
		return this.PlayerAiOption<IDisablePlayerAiControl>().Value;
	}

	public IEnablePlayerAiControl PlayerAiOptionAsIEnablePlayerAiControl()
	{
		return this.PlayerAiOption<IEnablePlayerAiControl>().Value;
	}
}
