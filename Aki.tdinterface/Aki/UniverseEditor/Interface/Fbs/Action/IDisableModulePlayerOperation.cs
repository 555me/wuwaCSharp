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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IDisableModulePlayerOperation> CreateIDisableModulePlayerOperation(FlatBufferBuilder builder, EPlayerOperationType Type = EPlayerOperationType.EnableAll, TMoveOperation MoveOption_type = TMoveOperation.NONE, int MoveOptionOffset = 0, TSkillOperation SkillOption_type = TSkillOperation.NONE, int SkillOptionOffset = 0, TCameraOperation CameraOption_type = TCameraOperation.NONE, int CameraOptionOffset = 0, TUiOperation UiOption_type = TUiOperation.NONE, int UiOptionOffset = 0, TSceneInteractionOperation SceneInteractionOption_type = TSceneInteractionOperation.NONE, int SceneInteractionOptionOffset = 0, TPlayerAiControl PlayerAiOption_type = TPlayerAiControl.NONE, int PlayerAiOptionOffset = 0)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddPlayerAiOption(builder, PlayerAiOptionOffset);
		AddSceneInteractionOption(builder, SceneInteractionOptionOffset);
		AddUiOption(builder, UiOptionOffset);
		AddCameraOption(builder, CameraOptionOffset);
		AddSkillOption(builder, SkillOptionOffset);
		AddMoveOption(builder, MoveOptionOffset);
		AddPlayerAiOptionType(builder, PlayerAiOption_type);
		AddSceneInteractionOptionType(builder, SceneInteractionOption_type);
		AddUiOptionType(builder, UiOption_type);
		AddCameraOptionType(builder, CameraOption_type);
		AddSkillOptionType(builder, SkillOption_type);
		AddMoveOptionType(builder, MoveOption_type);
		AddType(builder, Type);
		return EndIDisableModulePlayerOperation(builder);
	}

	public static void StartIDisableModulePlayerOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayerOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMoveOptionType(FlatBufferBuilder builder, TMoveOperation moveOptionType)
	{
		builder.AddByte(1, (byte)moveOptionType, (byte)0);
	}

	public static void AddMoveOption(FlatBufferBuilder builder, int moveOptionOffset)
	{
		builder.AddOffset(2, moveOptionOffset, 0);
	}

	public static void AddSkillOptionType(FlatBufferBuilder builder, TSkillOperation skillOptionType)
	{
		builder.AddByte(3, (byte)skillOptionType, (byte)0);
	}

	public static void AddSkillOption(FlatBufferBuilder builder, int skillOptionOffset)
	{
		builder.AddOffset(4, skillOptionOffset, 0);
	}

	public static void AddCameraOptionType(FlatBufferBuilder builder, TCameraOperation cameraOptionType)
	{
		builder.AddByte(5, (byte)cameraOptionType, (byte)0);
	}

	public static void AddCameraOption(FlatBufferBuilder builder, int cameraOptionOffset)
	{
		builder.AddOffset(6, cameraOptionOffset, 0);
	}

	public static void AddUiOptionType(FlatBufferBuilder builder, TUiOperation uiOptionType)
	{
		builder.AddByte(7, (byte)uiOptionType, (byte)0);
	}

	public static void AddUiOption(FlatBufferBuilder builder, int uiOptionOffset)
	{
		builder.AddOffset(8, uiOptionOffset, 0);
	}

	public static void AddSceneInteractionOptionType(FlatBufferBuilder builder, TSceneInteractionOperation sceneInteractionOptionType)
	{
		builder.AddByte(9, (byte)sceneInteractionOptionType, (byte)0);
	}

	public static void AddSceneInteractionOption(FlatBufferBuilder builder, int sceneInteractionOptionOffset)
	{
		builder.AddOffset(10, sceneInteractionOptionOffset, 0);
	}

	public static void AddPlayerAiOptionType(FlatBufferBuilder builder, TPlayerAiControl playerAiOptionType)
	{
		builder.AddByte(11, (byte)playerAiOptionType, (byte)0);
	}

	public static void AddPlayerAiOption(FlatBufferBuilder builder, int playerAiOptionOffset)
	{
		builder.AddOffset(12, playerAiOptionOffset, 0);
	}

	public static Offset<IDisableModulePlayerOperation> EndIDisableModulePlayerOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisableModulePlayerOperation>(builder.EndTable());
	}

	public IDisableModulePlayerOperationT UnPack()
	{
		IDisableModulePlayerOperationT disableModulePlayerOperationT = new IDisableModulePlayerOperationT();
		UnPackTo(disableModulePlayerOperationT);
		return disableModulePlayerOperationT;
	}

	public void UnPackTo(IDisableModulePlayerOperationT _o)
	{
		_o.Type = Type;
		_o.MoveOption = new TMoveOperationUnion();
		_o.MoveOption.Type = MoveOptionType;
		switch (MoveOptionType)
		{
		case TMoveOperation.IDisableMoveOperation:
			_o.MoveOption.Value = (this.MoveOption<IDisableMoveOperation>().HasValue ? this.MoveOption<IDisableMoveOperation>().Value.UnPack() : null);
			break;
		case TMoveOperation.IEnableMoveOperation:
			_o.MoveOption.Value = (this.MoveOption<IEnableMoveOperation>().HasValue ? this.MoveOption<IEnableMoveOperation>().Value.UnPack() : null);
			break;
		}
		_o.SkillOption = new TSkillOperationUnion();
		_o.SkillOption.Type = SkillOptionType;
		switch (SkillOptionType)
		{
		case TSkillOperation.IDisableSectionalSkillOperation:
			_o.SkillOption.Value = (this.SkillOption<IDisableSectionalSkillOperation>().HasValue ? this.SkillOption<IDisableSectionalSkillOperation>().Value.UnPack() : null);
			break;
		case TSkillOperation.IDisableSkillOperation:
			_o.SkillOption.Value = (this.SkillOption<IDisableSkillOperation>().HasValue ? this.SkillOption<IDisableSkillOperation>().Value.UnPack() : null);
			break;
		case TSkillOperation.IEnableSkillOperation:
			_o.SkillOption.Value = (this.SkillOption<IEnableSkillOperation>().HasValue ? this.SkillOption<IEnableSkillOperation>().Value.UnPack() : null);
			break;
		}
		_o.CameraOption = new TCameraOperationUnion();
		_o.CameraOption.Type = CameraOptionType;
		switch (CameraOptionType)
		{
		case TCameraOperation.IDisableCameraOperation:
			_o.CameraOption.Value = (this.CameraOption<IDisableCameraOperation>().HasValue ? this.CameraOption<IDisableCameraOperation>().Value.UnPack() : null);
			break;
		case TCameraOperation.IEnableCameraOperation:
			_o.CameraOption.Value = (this.CameraOption<IEnableCameraOperation>().HasValue ? this.CameraOption<IEnableCameraOperation>().Value.UnPack() : null);
			break;
		case TCameraOperation.IEnableSectionalCameraOperation:
			_o.CameraOption.Value = (this.CameraOption<IEnableSectionalCameraOperation>().HasValue ? this.CameraOption<IEnableSectionalCameraOperation>().Value.UnPack() : null);
			break;
		}
		_o.UiOption = new TUiOperationUnion();
		_o.UiOption.Type = UiOptionType;
		switch (UiOptionType)
		{
		case TUiOperation.IDisableUiOperation:
			_o.UiOption.Value = (this.UiOption<IDisableUiOperation>().HasValue ? this.UiOption<IDisableUiOperation>().Value.UnPack() : null);
			break;
		case TUiOperation.IEnableSectionalUi:
			_o.UiOption.Value = (this.UiOption<IEnableSectionalUi>().HasValue ? this.UiOption<IEnableSectionalUi>().Value.UnPack() : null);
			break;
		case TUiOperation.IEnableUiOperation:
			_o.UiOption.Value = (this.UiOption<IEnableUiOperation>().HasValue ? this.UiOption<IEnableUiOperation>().Value.UnPack() : null);
			break;
		}
		_o.SceneInteractionOption = new TSceneInteractionOperationUnion();
		_o.SceneInteractionOption.Type = SceneInteractionOptionType;
		switch (SceneInteractionOptionType)
		{
		case TSceneInteractionOperation.IDisableSceneInteractionOperation:
			_o.SceneInteractionOption.Value = (this.SceneInteractionOption<IDisableSceneInteractionOperation>().HasValue ? this.SceneInteractionOption<IDisableSceneInteractionOperation>().Value.UnPack() : null);
			break;
		case TSceneInteractionOperation.IEnableSceneInteractionOperation:
			_o.SceneInteractionOption.Value = (this.SceneInteractionOption<IEnableSceneInteractionOperation>().HasValue ? this.SceneInteractionOption<IEnableSceneInteractionOperation>().Value.UnPack() : null);
			break;
		}
		_o.PlayerAiOption = new TPlayerAiControlUnion();
		_o.PlayerAiOption.Type = PlayerAiOptionType;
		switch (PlayerAiOptionType)
		{
		case TPlayerAiControl.IDisablePlayerAiControl:
			_o.PlayerAiOption.Value = (this.PlayerAiOption<IDisablePlayerAiControl>().HasValue ? this.PlayerAiOption<IDisablePlayerAiControl>().Value.UnPack() : null);
			break;
		case TPlayerAiControl.IEnablePlayerAiControl:
			_o.PlayerAiOption.Value = (this.PlayerAiOption<IEnablePlayerAiControl>().HasValue ? this.PlayerAiOption<IEnablePlayerAiControl>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IDisableModulePlayerOperation> Pack(FlatBufferBuilder builder, IDisableModulePlayerOperationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TMoveOperation moveOption_type = ((_o.MoveOption != null) ? _o.MoveOption.Type : TMoveOperation.NONE);
		int moveOptionOffset = ((_o.MoveOption != null) ? TMoveOperationUnion.Pack(builder, _o.MoveOption) : 0);
		TSkillOperation skillOption_type = ((_o.SkillOption != null) ? _o.SkillOption.Type : TSkillOperation.NONE);
		int skillOptionOffset = ((_o.SkillOption != null) ? TSkillOperationUnion.Pack(builder, _o.SkillOption) : 0);
		TCameraOperation cameraOption_type = ((_o.CameraOption != null) ? _o.CameraOption.Type : TCameraOperation.NONE);
		int cameraOptionOffset = ((_o.CameraOption != null) ? TCameraOperationUnion.Pack(builder, _o.CameraOption) : 0);
		TUiOperation uiOption_type = ((_o.UiOption != null) ? _o.UiOption.Type : TUiOperation.NONE);
		int uiOptionOffset = ((_o.UiOption != null) ? TUiOperationUnion.Pack(builder, _o.UiOption) : 0);
		TSceneInteractionOperation sceneInteractionOption_type = ((_o.SceneInteractionOption != null) ? _o.SceneInteractionOption.Type : TSceneInteractionOperation.NONE);
		int sceneInteractionOptionOffset = ((_o.SceneInteractionOption != null) ? TSceneInteractionOperationUnion.Pack(builder, _o.SceneInteractionOption) : 0);
		TPlayerAiControl playerAiOption_type = ((_o.PlayerAiOption != null) ? _o.PlayerAiOption.Type : TPlayerAiControl.NONE);
		int playerAiOptionOffset = ((_o.PlayerAiOption != null) ? TPlayerAiControlUnion.Pack(builder, _o.PlayerAiOption) : 0);
		return CreateIDisableModulePlayerOperation(builder, _o.Type, moveOption_type, moveOptionOffset, skillOption_type, skillOptionOffset, cameraOption_type, cameraOptionOffset, uiOption_type, uiOptionOffset, sceneInteractionOption_type, sceneInteractionOptionOffset, playerAiOption_type, playerAiOptionOffset);
	}
}
