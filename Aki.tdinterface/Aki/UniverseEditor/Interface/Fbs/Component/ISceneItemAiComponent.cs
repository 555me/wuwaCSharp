using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneItemAiComponent : IFlatbufferObject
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

	public ISceneItemPatrol? AiConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISceneItemPatrol).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ISceneItemAiComponent GetRootAsISceneItemAiComponent(ByteBuffer _bb)
	{
		return GetRootAsISceneItemAiComponent(_bb, default);
	}

	public static ISceneItemAiComponent GetRootAsISceneItemAiComponent(ByteBuffer _bb, ISceneItemAiComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneItemAiComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneItemAiComponent> CreateISceneItemAiComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<ISceneItemPatrol> AiConfigOffset = default(Offset<ISceneItemPatrol>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAiConfig(builder, AiConfigOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndISceneItemAiComponent(builder);
	}

	public static void StartISceneItemAiComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddAiConfig(FlatBufferBuilder builder, Offset<ISceneItemPatrol> aiConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, aiConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISceneItemAiComponent> EndISceneItemAiComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneItemAiComponent>(builder.EndTable());
	}

	public ISceneItemAiComponentT UnPack()
	{
		ISceneItemAiComponentT sceneItemAiComponentT = new ISceneItemAiComponentT();
		UnPackTo(sceneItemAiComponentT);
		return sceneItemAiComponentT;
	}

	public void UnPackTo(ISceneItemAiComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.AiConfig = (AiConfig.HasValue ? AiConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ISceneItemAiComponent> Pack(FlatBufferBuilder builder, ISceneItemAiComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISceneItemPatrol> aiConfigOffset = ((_o.AiConfig == null) ? default(Offset<ISceneItemPatrol>) : ISceneItemPatrol.Pack(builder, _o.AiConfig));
		return CreateISceneItemAiComponent(builder, _o.Disabled, aiConfigOffset, _o.NullMask);
	}
}
