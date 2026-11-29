using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGamePadInteractVibration : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string LongPressingEffect
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LongPressFinishedEffect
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

	public static IGamePadInteractVibration GetRootAsIGamePadInteractVibration(ByteBuffer _bb)
	{
		return GetRootAsIGamePadInteractVibration(_bb, default);
	}

	public static IGamePadInteractVibration GetRootAsIGamePadInteractVibration(ByteBuffer _bb, IGamePadInteractVibration obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGamePadInteractVibration __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLongPressingEffectBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetLongPressingEffectArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetLongPressFinishedEffectBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetLongPressFinishedEffectArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IGamePadInteractVibration> CreateIGamePadInteractVibration(FlatBufferBuilder builder, StringOffset LongPressingEffectOffset = default(StringOffset), StringOffset LongPressFinishedEffectOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLongPressFinishedEffect(builder, LongPressFinishedEffectOffset);
		AddLongPressingEffect(builder, LongPressingEffectOffset);
		return EndIGamePadInteractVibration(builder);
	}

	public static void StartIGamePadInteractVibration(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLongPressingEffect(FlatBufferBuilder builder, StringOffset longPressingEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, longPressingEffectOffset.Value, 0);
	}

	public static void AddLongPressFinishedEffect(FlatBufferBuilder builder, StringOffset longPressFinishedEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, longPressFinishedEffectOffset.Value, 0);
	}

	public static Offset<IGamePadInteractVibration> EndIGamePadInteractVibration(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGamePadInteractVibration>(builder.EndTable());
	}

	public IGamePadInteractVibrationT UnPack()
	{
		IGamePadInteractVibrationT gamePadInteractVibrationT = new IGamePadInteractVibrationT();
		UnPackTo(gamePadInteractVibrationT);
		return gamePadInteractVibrationT;
	}

	public void UnPackTo(IGamePadInteractVibrationT _o)
	{
		_o.LongPressingEffect = LongPressingEffect;
		_o.LongPressFinishedEffect = LongPressFinishedEffect;
	}

	public static Offset<IGamePadInteractVibration> Pack(FlatBufferBuilder builder, IGamePadInteractVibrationT _o)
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
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset longPressingEffectOffset = ((_o.LongPressingEffect == null) ? default(StringOffset) : builder.CreateString(_o.LongPressingEffect));
		StringOffset longPressFinishedEffectOffset = ((_o.LongPressFinishedEffect == null) ? default(StringOffset) : builder.CreateString(_o.LongPressFinishedEffect));
		return CreateIGamePadInteractVibration(builder, longPressingEffectOffset, longPressFinishedEffectOffset);
	}
}
