using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayDissolveEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEffectType.Effect;
			}
			return (EEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Path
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

	public IVector2? ScreenPos
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPlayDissolveEffectInActorPosConfig? PlayInActorPos
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayDissolveEffectInActorPosConfig).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public float Scale
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DissolveParam
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float FadeInTime
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float FadeOutTime
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool IsFullScreenMask
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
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

	public static IPlayDissolveEffect GetRootAsIPlayDissolveEffect(ByteBuffer _bb)
	{
		return GetRootAsIPlayDissolveEffect(_bb, default);
	}

	public static IPlayDissolveEffect GetRootAsIPlayDissolveEffect(ByteBuffer _bb, IPlayDissolveEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayDissolveEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IPlayDissolveEffect> CreateIPlayDissolveEffect(FlatBufferBuilder builder, EEffectType Type = EEffectType.Effect, StringOffset PathOffset = default(StringOffset), Offset<IVector2> ScreenPosOffset = default(Offset<IVector2>), IPlayDissolveEffectInActorPosConfigT PlayInActorPos = null, float Scale = 0f, float DissolveParam = 0f, float FadeInTime = 0f, float FadeOutTime = 0f, bool IsFullScreenMask = false, byte NullMask = 0)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddFadeOutTime(builder, FadeOutTime);
		AddFadeInTime(builder, FadeInTime);
		AddDissolveParam(builder, DissolveParam);
		AddScale(builder, Scale);
		AddPlayInActorPos(builder, IPlayDissolveEffectInActorPosConfig.Pack(builder, PlayInActorPos));
		AddScreenPos(builder, ScreenPosOffset);
		AddPath(builder, PathOffset);
		AddNullMask(builder, NullMask);
		AddIsFullScreenMask(builder, IsFullScreenMask);
		AddType(builder, Type);
		return EndIPlayDissolveEffect(builder);
	}

	public static void StartIPlayDissolveEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddType(FlatBufferBuilder builder, EEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPath(FlatBufferBuilder builder, StringOffset pathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pathOffset.Value, 0);
	}

	public static void AddScreenPos(FlatBufferBuilder builder, Offset<IVector2> screenPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, screenPosOffset.Value, 0);
	}

	public static void AddPlayInActorPos(FlatBufferBuilder builder, Offset<IPlayDissolveEffectInActorPosConfig> playInActorPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddStruct(3, playInActorPosOffset.Value, 0);
	}

	public static void AddScale(FlatBufferBuilder builder, float scale)
	{
		builder.AddFloat(4, scale, 0.0);
	}

	public static void AddDissolveParam(FlatBufferBuilder builder, float dissolveParam)
	{
		builder.AddFloat(5, dissolveParam, 0.0);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(6, fadeInTime, 0.0);
	}

	public static void AddFadeOutTime(FlatBufferBuilder builder, float fadeOutTime)
	{
		builder.AddFloat(7, fadeOutTime, 0.0);
	}

	public static void AddIsFullScreenMask(FlatBufferBuilder builder, bool isFullScreenMask)
	{
		builder.AddBool(8, isFullScreenMask, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IPlayDissolveEffect> EndIPlayDissolveEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayDissolveEffect>(builder.EndTable());
	}

	public IPlayDissolveEffectT UnPack()
	{
		IPlayDissolveEffectT playDissolveEffectT = new IPlayDissolveEffectT();
		UnPackTo(playDissolveEffectT);
		return playDissolveEffectT;
	}

	public void UnPackTo(IPlayDissolveEffectT _o)
	{
		_o.Type = Type;
		_o.Path = Path;
		_o.ScreenPos = (ScreenPos.HasValue ? ScreenPos.Value.UnPack() : null);
		_o.PlayInActorPos = (PlayInActorPos.HasValue ? PlayInActorPos.Value.UnPack() : null);
		_o.Scale = Scale;
		_o.DissolveParam = DissolveParam;
		_o.FadeInTime = FadeInTime;
		_o.FadeOutTime = FadeOutTime;
		_o.IsFullScreenMask = IsFullScreenMask;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayDissolveEffect> Pack(FlatBufferBuilder builder, IPlayDissolveEffectT _o)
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
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset pathOffset = ((_o.Path == null) ? default(StringOffset) : builder.CreateString(_o.Path));
		Offset<IVector2> screenPosOffset = ((_o.ScreenPos == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.ScreenPos));
		return CreateIPlayDissolveEffect(builder, _o.Type, pathOffset, screenPosOffset, _o.PlayInActorPos, _o.Scale, _o.DissolveParam, _o.FadeInTime, _o.FadeOutTime, _o.IsFullScreenMask, _o.NullMask);
	}
}
