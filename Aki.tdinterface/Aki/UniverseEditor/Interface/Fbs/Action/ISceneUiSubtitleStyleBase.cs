using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneUiSubtitleStyleBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSceneUiSubtitlePosition PositionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSceneUiSubtitlePosition.NONE;
			}
			return (TSceneUiSubtitlePosition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool LockFacingCamera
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

	public bool IsOccluded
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

	public ISceneUiSubtitleLocalizationConfig? LocalizationConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ISceneUiSubtitleLocalizationConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ESceneUiSubtitleStyleType Type
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return ESceneUiSubtitleStyleType.SceneUiSubtitleScatter;
			}
			return (ESceneUiSubtitleStyleType)__p.bb.Get(num + __p.bb_pos);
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneUiSubtitleStyleBase GetRootAsISceneUiSubtitleStyleBase(ByteBuffer _bb)
	{
		return GetRootAsISceneUiSubtitleStyleBase(_bb, default);
	}

	public static ISceneUiSubtitleStyleBase GetRootAsISceneUiSubtitleStyleBase(ByteBuffer _bb, ISceneUiSubtitleStyleBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneUiSubtitleStyleBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Position<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISceneUiSubtitlePosition PositionAsISceneUiSubtitlePosition()
	{
		return this.Position<ISceneUiSubtitlePosition>().Value;
	}

	public ISceneUiSubtitlePositionEntity PositionAsISceneUiSubtitlePositionEntity()
	{
		return this.Position<ISceneUiSubtitlePositionEntity>().Value;
	}

	public static Offset<ISceneUiSubtitleStyleBase> CreateISceneUiSubtitleStyleBase(FlatBufferBuilder builder, TSceneUiSubtitlePosition Position_type = TSceneUiSubtitlePosition.NONE, int PositionOffset = 0, bool LockFacingCamera = false, bool IsOccluded = false, Offset<ISceneUiSubtitleLocalizationConfig> LocalizationConfigOffset = default(Offset<ISceneUiSubtitleLocalizationConfig>), ESceneUiSubtitleStyleType Type = ESceneUiSubtitleStyleType.SceneUiSubtitleScatter, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddLocalizationConfig(builder, LocalizationConfigOffset);
		AddPosition(builder, PositionOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		AddIsOccluded(builder, IsOccluded);
		AddLockFacingCamera(builder, LockFacingCamera);
		AddPositionType(builder, Position_type);
		return EndISceneUiSubtitleStyleBase(builder);
	}

	public static void StartISceneUiSubtitleStyleBase(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddPositionType(FlatBufferBuilder builder, TSceneUiSubtitlePosition positionType)
	{
		builder.AddByte(0, (byte)positionType, (byte)0);
	}

	public static void AddPosition(FlatBufferBuilder builder, int positionOffset)
	{
		builder.AddOffset(1, positionOffset, 0);
	}

	public static void AddLockFacingCamera(FlatBufferBuilder builder, bool lockFacingCamera)
	{
		builder.AddBool(2, lockFacingCamera, false);
	}

	public static void AddIsOccluded(FlatBufferBuilder builder, bool isOccluded)
	{
		builder.AddBool(3, isOccluded, false);
	}

	public static void AddLocalizationConfig(FlatBufferBuilder builder, Offset<ISceneUiSubtitleLocalizationConfig> localizationConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, localizationConfigOffset.Value, 0);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneUiSubtitleStyleType type)
	{
		builder.AddByte(5, (byte)type, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ISceneUiSubtitleStyleBase> EndISceneUiSubtitleStyleBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneUiSubtitleStyleBase>(builder.EndTable());
	}

	public ISceneUiSubtitleStyleBaseT UnPack()
	{
		ISceneUiSubtitleStyleBaseT sceneUiSubtitleStyleBaseT = new ISceneUiSubtitleStyleBaseT();
		UnPackTo(sceneUiSubtitleStyleBaseT);
		return sceneUiSubtitleStyleBaseT;
	}

	public void UnPackTo(ISceneUiSubtitleStyleBaseT _o)
	{
		_o.Position = new TSceneUiSubtitlePositionUnion();
		_o.Position.Type = PositionType;
		switch (PositionType)
		{
		case TSceneUiSubtitlePosition.ISceneUiSubtitlePosition:
			_o.Position.Value = (this.Position<ISceneUiSubtitlePosition>().HasValue ? this.Position<ISceneUiSubtitlePosition>().Value.UnPack() : null);
			break;
		case TSceneUiSubtitlePosition.ISceneUiSubtitlePositionEntity:
			_o.Position.Value = (this.Position<ISceneUiSubtitlePositionEntity>().HasValue ? this.Position<ISceneUiSubtitlePositionEntity>().Value.UnPack() : null);
			break;
		}
		_o.LockFacingCamera = LockFacingCamera;
		_o.IsOccluded = IsOccluded;
		_o.LocalizationConfig = (LocalizationConfig.HasValue ? LocalizationConfig.Value.UnPack() : null);
		_o.Type = Type;
		_o.NullMask = NullMask;
	}

	public static Offset<ISceneUiSubtitleStyleBase> Pack(FlatBufferBuilder builder, ISceneUiSubtitleStyleBaseT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSceneUiSubtitlePosition position_type = ((_o.Position != null) ? _o.Position.Type : TSceneUiSubtitlePosition.NONE);
		int positionOffset = ((_o.Position != null) ? TSceneUiSubtitlePositionUnion.Pack(builder, _o.Position) : 0);
		Offset<ISceneUiSubtitleLocalizationConfig> localizationConfigOffset = ((_o.LocalizationConfig == null) ? default(Offset<ISceneUiSubtitleLocalizationConfig>) : ISceneUiSubtitleLocalizationConfig.Pack(builder, _o.LocalizationConfig));
		return CreateISceneUiSubtitleStyleBase(builder, position_type, positionOffset, _o.LockFacingCamera, _o.IsOccluded, localizationConfigOffset, _o.Type, _o.NullMask);
	}
}
