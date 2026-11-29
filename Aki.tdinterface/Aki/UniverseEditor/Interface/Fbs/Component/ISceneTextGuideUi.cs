using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneTextGuideUi : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneTextType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneTextType.SubtitleWithVoice;
			}
			return (ESceneTextType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ISceneTextGuideUiScaleConfig? ScaleConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISceneTextGuideUiScaleConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISceneTextGuideUiContent? Content
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISceneTextGuideUiContent).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneTextGuideUi GetRootAsISceneTextGuideUi(ByteBuffer _bb)
	{
		return GetRootAsISceneTextGuideUi(_bb, default);
	}

	public static ISceneTextGuideUi GetRootAsISceneTextGuideUi(ByteBuffer _bb, ISceneTextGuideUi obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneTextGuideUi __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneTextGuideUi> CreateISceneTextGuideUi(FlatBufferBuilder builder, ESceneTextType Type = ESceneTextType.SubtitleWithVoice, Offset<ISceneTextGuideUiScaleConfig> ScaleConfigOffset = default(Offset<ISceneTextGuideUiScaleConfig>), Offset<ISceneTextGuideUiContent> ContentOffset = default(Offset<ISceneTextGuideUiContent>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddContent(builder, ContentOffset);
		AddScaleConfig(builder, ScaleConfigOffset);
		AddType(builder, Type);
		return EndISceneTextGuideUi(builder);
	}

	public static void StartISceneTextGuideUi(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneTextType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddScaleConfig(FlatBufferBuilder builder, Offset<ISceneTextGuideUiScaleConfig> scaleConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, scaleConfigOffset.Value, 0);
	}

	public static void AddContent(FlatBufferBuilder builder, Offset<ISceneTextGuideUiContent> contentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, contentOffset.Value, 0);
	}

	public static Offset<ISceneTextGuideUi> EndISceneTextGuideUi(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneTextGuideUi>(builder.EndTable());
	}

	public ISceneTextGuideUiT UnPack()
	{
		ISceneTextGuideUiT sceneTextGuideUiT = new ISceneTextGuideUiT();
		UnPackTo(sceneTextGuideUiT);
		return sceneTextGuideUiT;
	}

	public void UnPackTo(ISceneTextGuideUiT _o)
	{
		_o.Type = Type;
		_o.ScaleConfig = (ScaleConfig.HasValue ? ScaleConfig.Value.UnPack() : null);
		_o.Content = (Content.HasValue ? Content.Value.UnPack() : null);
	}

	public static Offset<ISceneTextGuideUi> Pack(FlatBufferBuilder builder, ISceneTextGuideUiT _o)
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
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISceneTextGuideUiScaleConfig> scaleConfigOffset = ((_o.ScaleConfig == null) ? default(Offset<ISceneTextGuideUiScaleConfig>) : ISceneTextGuideUiScaleConfig.Pack(builder, _o.ScaleConfig));
		Offset<ISceneTextGuideUiContent> contentOffset = ((_o.Content == null) ? default(Offset<ISceneTextGuideUiContent>) : ISceneTextGuideUiContent.Pack(builder, _o.Content));
		return CreateISceneTextGuideUi(builder, _o.Type, scaleConfigOffset, contentOffset);
	}
}
