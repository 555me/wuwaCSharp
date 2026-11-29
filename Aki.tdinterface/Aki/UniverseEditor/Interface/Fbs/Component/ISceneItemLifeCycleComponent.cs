using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneItemLifeCycleComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public ICreateStageConfig? CreateStageConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICreateStageConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDestroyStageConfig? DestroyStageConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IDestroyStageConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneItemLifeCycleComponent GetRootAsISceneItemLifeCycleComponent(ByteBuffer _bb)
	{
		return GetRootAsISceneItemLifeCycleComponent(_bb, default);
	}

	public static ISceneItemLifeCycleComponent GetRootAsISceneItemLifeCycleComponent(ByteBuffer _bb, ISceneItemLifeCycleComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneItemLifeCycleComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneItemLifeCycleComponent> CreateISceneItemLifeCycleComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<ICreateStageConfig> CreateStageConfigOffset = default(Offset<ICreateStageConfig>), Offset<IDestroyStageConfig> DestroyStageConfigOffset = default(Offset<IDestroyStageConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDestroyStageConfig(builder, DestroyStageConfigOffset);
		AddCreateStageConfig(builder, CreateStageConfigOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndISceneItemLifeCycleComponent(builder);
	}

	public static void StartISceneItemLifeCycleComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddCreateStageConfig(FlatBufferBuilder builder, Offset<ICreateStageConfig> createStageConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, createStageConfigOffset.Value, 0);
	}

	public static void AddDestroyStageConfig(FlatBufferBuilder builder, Offset<IDestroyStageConfig> destroyStageConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, destroyStageConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISceneItemLifeCycleComponent> EndISceneItemLifeCycleComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneItemLifeCycleComponent>(builder.EndTable());
	}

	public ISceneItemLifeCycleComponentT UnPack()
	{
		ISceneItemLifeCycleComponentT sceneItemLifeCycleComponentT = new ISceneItemLifeCycleComponentT();
		UnPackTo(sceneItemLifeCycleComponentT);
		return sceneItemLifeCycleComponentT;
	}

	public void UnPackTo(ISceneItemLifeCycleComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.CreateStageConfig = (CreateStageConfig.HasValue ? CreateStageConfig.Value.UnPack() : null);
		_o.DestroyStageConfig = (DestroyStageConfig.HasValue ? DestroyStageConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ISceneItemLifeCycleComponent> Pack(FlatBufferBuilder builder, ISceneItemLifeCycleComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICreateStageConfig> createStageConfigOffset = ((_o.CreateStageConfig == null) ? default(Offset<ICreateStageConfig>) : ICreateStageConfig.Pack(builder, _o.CreateStageConfig));
		Offset<IDestroyStageConfig> destroyStageConfigOffset = ((_o.DestroyStageConfig == null) ? default(Offset<IDestroyStageConfig>) : IDestroyStageConfig.Pack(builder, _o.DestroyStageConfig));
		return CreateISceneItemLifeCycleComponent(builder, _o.Disabled, createStageConfigOffset, destroyStageConfigOffset, _o.NullMask);
	}
}
