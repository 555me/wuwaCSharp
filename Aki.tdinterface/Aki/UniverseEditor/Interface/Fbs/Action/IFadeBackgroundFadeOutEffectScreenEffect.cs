using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeBackgroundFadeOutEffectScreenEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFadeBackgroundFadeOutEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFadeBackgroundFadeOutEffectType.Black;
			}
			return (EFadeBackgroundFadeOutEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ScreenEffect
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFadeBackgroundFadeOutEffectScreenEffect GetRootAsIFadeBackgroundFadeOutEffectScreenEffect(ByteBuffer _bb)
	{
		return GetRootAsIFadeBackgroundFadeOutEffectScreenEffect(_bb, default);
	}

	public static IFadeBackgroundFadeOutEffectScreenEffect GetRootAsIFadeBackgroundFadeOutEffectScreenEffect(ByteBuffer _bb, IFadeBackgroundFadeOutEffectScreenEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeBackgroundFadeOutEffectScreenEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetScreenEffectBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetScreenEffectArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IFadeBackgroundFadeOutEffectScreenEffect> CreateIFadeBackgroundFadeOutEffectScreenEffect(FlatBufferBuilder builder, EFadeBackgroundFadeOutEffectType Type = EFadeBackgroundFadeOutEffectType.Black, StringOffset ScreenEffectOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddScreenEffect(builder, ScreenEffectOffset);
		AddType(builder, Type);
		return EndIFadeBackgroundFadeOutEffectScreenEffect(builder);
	}

	public static void StartIFadeBackgroundFadeOutEffectScreenEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EFadeBackgroundFadeOutEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddScreenEffect(FlatBufferBuilder builder, StringOffset screenEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, screenEffectOffset.Value, 0);
	}

	public static Offset<IFadeBackgroundFadeOutEffectScreenEffect> EndIFadeBackgroundFadeOutEffectScreenEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFadeBackgroundFadeOutEffectScreenEffect>(builder.EndTable());
	}

	public IFadeBackgroundFadeOutEffectScreenEffectT UnPack()
	{
		IFadeBackgroundFadeOutEffectScreenEffectT fadeBackgroundFadeOutEffectScreenEffectT = new IFadeBackgroundFadeOutEffectScreenEffectT();
		UnPackTo(fadeBackgroundFadeOutEffectScreenEffectT);
		return fadeBackgroundFadeOutEffectScreenEffectT;
	}

	public void UnPackTo(IFadeBackgroundFadeOutEffectScreenEffectT _o)
	{
		_o.Type = Type;
		_o.ScreenEffect = ScreenEffect;
	}

	public static Offset<IFadeBackgroundFadeOutEffectScreenEffect> Pack(FlatBufferBuilder builder, IFadeBackgroundFadeOutEffectScreenEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset screenEffectOffset = ((_o.ScreenEffect == null) ? default(StringOffset) : builder.CreateString(_o.ScreenEffect));
		return CreateIFadeBackgroundFadeOutEffectScreenEffect(builder, _o.Type, screenEffectOffset);
	}
}
