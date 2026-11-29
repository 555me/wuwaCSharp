using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILongPressEffectConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string CameraShakeBpPath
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

	public string LongPressSound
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

	public IGamePadInteractVibration? GamePadVibration
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IGamePadInteractVibration).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string LongPressScreenEffect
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

	public int PlayEffectsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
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

	public static ILongPressEffectConfig GetRootAsILongPressEffectConfig(ByteBuffer _bb)
	{
		return GetRootAsILongPressEffectConfig(_bb, default);
	}

	public static ILongPressEffectConfig GetRootAsILongPressEffectConfig(ByteBuffer _bb, ILongPressEffectConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILongPressEffectConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCameraShakeBpPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetCameraShakeBpPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetLongPressSoundBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetLongPressSoundArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetLongPressScreenEffectBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetLongPressScreenEffectArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public string PlayEffects(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<ILongPressEffectConfig> CreateILongPressEffectConfig(FlatBufferBuilder builder, StringOffset CameraShakeBpPathOffset = default(StringOffset), StringOffset LongPressSoundOffset = default(StringOffset), Offset<IGamePadInteractVibration> GamePadVibrationOffset = default(Offset<IGamePadInteractVibration>), StringOffset LongPressScreenEffectOffset = default(StringOffset), VectorOffset PlayEffectsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddPlayEffects(builder, PlayEffectsOffset);
		AddLongPressScreenEffect(builder, LongPressScreenEffectOffset);
		AddGamePadVibration(builder, GamePadVibrationOffset);
		AddLongPressSound(builder, LongPressSoundOffset);
		AddCameraShakeBpPath(builder, CameraShakeBpPathOffset);
		AddNullMask(builder, NullMask);
		return EndILongPressEffectConfig(builder);
	}

	public static void StartILongPressEffectConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddCameraShakeBpPath(FlatBufferBuilder builder, StringOffset cameraShakeBpPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, cameraShakeBpPathOffset.Value, 0);
	}

	public static void AddLongPressSound(FlatBufferBuilder builder, StringOffset longPressSoundOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, longPressSoundOffset.Value, 0);
	}

	public static void AddGamePadVibration(FlatBufferBuilder builder, Offset<IGamePadInteractVibration> gamePadVibrationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, gamePadVibrationOffset.Value, 0);
	}

	public static void AddLongPressScreenEffect(FlatBufferBuilder builder, StringOffset longPressScreenEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, longPressScreenEffectOffset.Value, 0);
	}

	public static void AddPlayEffects(FlatBufferBuilder builder, VectorOffset playEffectsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, playEffectsOffset.Value, 0);
	}

	public static VectorOffset CreatePlayEffectsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayEffectsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayEffectsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayEffectsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPlayEffectsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ILongPressEffectConfig> EndILongPressEffectConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILongPressEffectConfig>(builder.EndTable());
	}

	public ILongPressEffectConfigT UnPack()
	{
		ILongPressEffectConfigT longPressEffectConfigT = new ILongPressEffectConfigT();
		UnPackTo(longPressEffectConfigT);
		return longPressEffectConfigT;
	}

	public void UnPackTo(ILongPressEffectConfigT _o)
	{
		_o.CameraShakeBpPath = CameraShakeBpPath;
		_o.LongPressSound = LongPressSound;
		_o.GamePadVibration = (GamePadVibration.HasValue ? GamePadVibration.Value.UnPack() : null);
		_o.LongPressScreenEffect = LongPressScreenEffect;
		_o.PlayEffects = new List<string>();
		for (int i = 0; i < PlayEffectsLength; i++)
		{
			_o.PlayEffects.Add(PlayEffects(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ILongPressEffectConfig> Pack(FlatBufferBuilder builder, ILongPressEffectConfigT _o)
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
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset cameraShakeBpPathOffset = ((_o.CameraShakeBpPath == null) ? default(StringOffset) : builder.CreateString(_o.CameraShakeBpPath));
		StringOffset longPressSoundOffset = ((_o.LongPressSound == null) ? default(StringOffset) : builder.CreateString(_o.LongPressSound));
		Offset<IGamePadInteractVibration> gamePadVibrationOffset = ((_o.GamePadVibration == null) ? default(Offset<IGamePadInteractVibration>) : IGamePadInteractVibration.Pack(builder, _o.GamePadVibration));
		StringOffset longPressScreenEffectOffset = ((_o.LongPressScreenEffect == null) ? default(StringOffset) : builder.CreateString(_o.LongPressScreenEffect));
		VectorOffset playEffectsOffset = default;
		if (_o.PlayEffects != null)
		{
			StringOffset[] array = new StringOffset[_o.PlayEffects.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.PlayEffects[i]);
			}
			playEffectsOffset = CreatePlayEffectsVector(builder, array);
		}
		return CreateILongPressEffectConfig(builder, cameraShakeBpPathOffset, longPressSoundOffset, gamePadVibrationOffset, longPressScreenEffectOffset, playEffectsOffset, _o.NullMask);
	}
}
