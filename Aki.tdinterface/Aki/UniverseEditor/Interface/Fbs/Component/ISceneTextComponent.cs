using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneTextComponent : IFlatbufferObject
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

	public string DisplayState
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

	public IPosAndRot? RelativeTransform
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

	public TSceneText TextConfigType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TSceneText.NONE;
			}
			return (TSceneText)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static ISceneTextComponent GetRootAsISceneTextComponent(ByteBuffer _bb)
	{
		return GetRootAsISceneTextComponent(_bb, default);
	}

	public static ISceneTextComponent GetRootAsISceneTextComponent(ByteBuffer _bb, ISceneTextComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneTextComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDisplayStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDisplayStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? TextConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISceneTextGuideUi TextConfigAsISceneTextGuideUi()
	{
		return this.TextConfig<ISceneTextGuideUi>().Value;
	}

	public ISceneTextSubtitleWithVoice TextConfigAsISceneTextSubtitleWithVoice()
	{
		return this.TextConfig<ISceneTextSubtitleWithVoice>().Value;
	}

	public static Offset<ISceneTextComponent> CreateISceneTextComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset DisplayStateOffset = default(StringOffset), Offset<IPosAndRot> RelativeTransformOffset = default(Offset<IPosAndRot>), TSceneText TextConfig_type = TSceneText.NONE, int TextConfigOffset = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddTextConfig(builder, TextConfigOffset);
		AddRelativeTransform(builder, RelativeTransformOffset);
		AddDisplayState(builder, DisplayStateOffset);
		AddNullMask(builder, NullMask);
		AddTextConfigType(builder, TextConfig_type);
		AddDisabled(builder, Disabled);
		return EndISceneTextComponent(builder);
	}

	public static void StartISceneTextComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddDisplayState(FlatBufferBuilder builder, StringOffset displayStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, displayStateOffset.Value, 0);
	}

	public static void AddRelativeTransform(FlatBufferBuilder builder, Offset<IPosAndRot> relativeTransformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, relativeTransformOffset.Value, 0);
	}

	public static void AddTextConfigType(FlatBufferBuilder builder, TSceneText textConfigType)
	{
		builder.AddByte(3, (byte)textConfigType, (byte)0);
	}

	public static void AddTextConfig(FlatBufferBuilder builder, int textConfigOffset)
	{
		builder.AddOffset(4, textConfigOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ISceneTextComponent> EndISceneTextComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneTextComponent>(builder.EndTable());
	}

	public ISceneTextComponentT UnPack()
	{
		ISceneTextComponentT sceneTextComponentT = new ISceneTextComponentT();
		UnPackTo(sceneTextComponentT);
		return sceneTextComponentT;
	}

	public void UnPackTo(ISceneTextComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.DisplayState = DisplayState;
		_o.RelativeTransform = (RelativeTransform.HasValue ? RelativeTransform.Value.UnPack() : null);
		_o.TextConfig = new TSceneTextUnion();
		_o.TextConfig.Type = TextConfigType;
		switch (TextConfigType)
		{
		case TSceneText.ISceneTextGuideUi:
			_o.TextConfig.Value = (this.TextConfig<ISceneTextGuideUi>().HasValue ? this.TextConfig<ISceneTextGuideUi>().Value.UnPack() : null);
			break;
		case TSceneText.ISceneTextSubtitleWithVoice:
			_o.TextConfig.Value = (this.TextConfig<ISceneTextSubtitleWithVoice>().HasValue ? this.TextConfig<ISceneTextSubtitleWithVoice>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISceneTextComponent> Pack(FlatBufferBuilder builder, ISceneTextComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset displayStateOffset = ((_o.DisplayState == null) ? default(StringOffset) : builder.CreateString(_o.DisplayState));
		Offset<IPosAndRot> relativeTransformOffset = ((_o.RelativeTransform == null) ? default(Offset<IPosAndRot>) : IPosAndRot.Pack(builder, _o.RelativeTransform));
		TSceneText textConfig_type = ((_o.TextConfig != null) ? _o.TextConfig.Type : TSceneText.NONE);
		int textConfigOffset = ((_o.TextConfig != null) ? TSceneTextUnion.Pack(builder, _o.TextConfig) : 0);
		return CreateISceneTextComponent(builder, _o.Disabled, displayStateOffset, relativeTransformOffset, textConfig_type, textConfigOffset, _o.NullMask);
	}
}
