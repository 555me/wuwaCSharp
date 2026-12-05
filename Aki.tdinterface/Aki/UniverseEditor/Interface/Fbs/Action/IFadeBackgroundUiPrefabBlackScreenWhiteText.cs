using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeBackgroundUiPrefabBlackScreenWhiteText : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFadeBackgroundUiPrefabType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFadeBackgroundUiPrefabType.BlackScreenWhiteText;
			}
			return (EFadeBackgroundUiPrefabType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EBlackScreenWhiteTextStartAnimName StartAnimName
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EBlackScreenWhiteTextStartAnimName.Start01;
			}
			return (EBlackScreenWhiteTextStartAnimName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Text
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AudioEvent
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFadeBackgroundUiPrefabBlackScreenWhiteText GetRootAsIFadeBackgroundUiPrefabBlackScreenWhiteText(ByteBuffer _bb)
	{
		return GetRootAsIFadeBackgroundUiPrefabBlackScreenWhiteText(_bb, default);
	}

	public static IFadeBackgroundUiPrefabBlackScreenWhiteText GetRootAsIFadeBackgroundUiPrefabBlackScreenWhiteText(ByteBuffer _bb, IFadeBackgroundUiPrefabBlackScreenWhiteText obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeBackgroundUiPrefabBlackScreenWhiteText __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTextBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTextArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetAudioEventBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetAudioEventArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IFadeBackgroundUiPrefabBlackScreenWhiteText> CreateIFadeBackgroundUiPrefabBlackScreenWhiteText(FlatBufferBuilder builder, EFadeBackgroundUiPrefabType Type = EFadeBackgroundUiPrefabType.BlackScreenWhiteText, EBlackScreenWhiteTextStartAnimName StartAnimName = EBlackScreenWhiteTextStartAnimName.Start01, StringOffset TextOffset = default(StringOffset), StringOffset AudioEventOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddAudioEvent(builder, AudioEventOffset);
		AddText(builder, TextOffset);
		AddStartAnimName(builder, StartAnimName);
		AddType(builder, Type);
		return EndIFadeBackgroundUiPrefabBlackScreenWhiteText(builder);
	}

	public static void StartIFadeBackgroundUiPrefabBlackScreenWhiteText(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EFadeBackgroundUiPrefabType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStartAnimName(FlatBufferBuilder builder, EBlackScreenWhiteTextStartAnimName startAnimName)
	{
		builder.AddByte(1, (byte)startAnimName, (byte)0);
	}

	public static void AddText(FlatBufferBuilder builder, StringOffset textOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, textOffset.Value, 0);
	}

	public static void AddAudioEvent(FlatBufferBuilder builder, StringOffset audioEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, audioEventOffset.Value, 0);
	}

	public static Offset<IFadeBackgroundUiPrefabBlackScreenWhiteText> EndIFadeBackgroundUiPrefabBlackScreenWhiteText(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFadeBackgroundUiPrefabBlackScreenWhiteText>(builder.EndTable());
	}

	public IFadeBackgroundUiPrefabBlackScreenWhiteTextT UnPack()
	{
		IFadeBackgroundUiPrefabBlackScreenWhiteTextT fadeBackgroundUiPrefabBlackScreenWhiteTextT = new IFadeBackgroundUiPrefabBlackScreenWhiteTextT();
		UnPackTo(fadeBackgroundUiPrefabBlackScreenWhiteTextT);
		return fadeBackgroundUiPrefabBlackScreenWhiteTextT;
	}

	public void UnPackTo(IFadeBackgroundUiPrefabBlackScreenWhiteTextT _o)
	{
		_o.Type = Type;
		_o.StartAnimName = StartAnimName;
		_o.Text = Text;
		_o.AudioEvent = AudioEvent;
	}

	public static Offset<IFadeBackgroundUiPrefabBlackScreenWhiteText> Pack(FlatBufferBuilder builder, IFadeBackgroundUiPrefabBlackScreenWhiteTextT _o)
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset textOffset = ((_o.Text == null) ? default(StringOffset) : builder.CreateString(_o.Text));
		StringOffset audioEventOffset = ((_o.AudioEvent == null) ? default(StringOffset) : builder.CreateString(_o.AudioEvent));
		return CreateIFadeBackgroundUiPrefabBlackScreenWhiteText(builder, _o.Type, _o.StartAnimName, textOffset, audioEventOffset);
	}
}
