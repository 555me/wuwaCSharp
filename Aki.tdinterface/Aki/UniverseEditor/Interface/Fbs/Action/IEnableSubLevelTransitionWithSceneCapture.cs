using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableSubLevelTransitionWithSceneCapture : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableSubLevelTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableSubLevelTransitionType.SceneCapture;
			}
			return (EEnableSubLevelTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string SceneCaptureEffect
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

	public string ScreenEffect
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

	public string ScreenEffectLoop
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

	public float DelayTime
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

	public bool IsAllowInput
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IEnableSubLevelTransitionWithSceneCapture GetRootAsIEnableSubLevelTransitionWithSceneCapture(ByteBuffer _bb)
	{
		return GetRootAsIEnableSubLevelTransitionWithSceneCapture(_bb, default);
	}

	public static IEnableSubLevelTransitionWithSceneCapture GetRootAsIEnableSubLevelTransitionWithSceneCapture(ByteBuffer _bb, IEnableSubLevelTransitionWithSceneCapture obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableSubLevelTransitionWithSceneCapture __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSceneCaptureEffectBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSceneCaptureEffectArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetScreenEffectBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetScreenEffectArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetScreenEffectLoopBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetScreenEffectLoopArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IEnableSubLevelTransitionWithSceneCapture> CreateIEnableSubLevelTransitionWithSceneCapture(FlatBufferBuilder builder, EEnableSubLevelTransitionType Type = EEnableSubLevelTransitionType.SceneCapture, StringOffset SceneCaptureEffectOffset = default(StringOffset), StringOffset ScreenEffectOffset = default(StringOffset), StringOffset ScreenEffectLoopOffset = default(StringOffset), float DelayTime = 0f, bool IsAllowInput = false, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddDelayTime(builder, DelayTime);
		AddScreenEffectLoop(builder, ScreenEffectLoopOffset);
		AddScreenEffect(builder, ScreenEffectOffset);
		AddSceneCaptureEffect(builder, SceneCaptureEffectOffset);
		AddNullMask(builder, NullMask);
		AddIsAllowInput(builder, IsAllowInput);
		AddType(builder, Type);
		return EndIEnableSubLevelTransitionWithSceneCapture(builder);
	}

	public static void StartIEnableSubLevelTransitionWithSceneCapture(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EEnableSubLevelTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSceneCaptureEffect(FlatBufferBuilder builder, StringOffset sceneCaptureEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, sceneCaptureEffectOffset.Value, 0);
	}

	public static void AddScreenEffect(FlatBufferBuilder builder, StringOffset screenEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, screenEffectOffset.Value, 0);
	}

	public static void AddScreenEffectLoop(FlatBufferBuilder builder, StringOffset screenEffectLoopOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, screenEffectLoopOffset.Value, 0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(4, delayTime, 0.0);
	}

	public static void AddIsAllowInput(FlatBufferBuilder builder, bool isAllowInput)
	{
		builder.AddBool(5, isAllowInput, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IEnableSubLevelTransitionWithSceneCapture> EndIEnableSubLevelTransitionWithSceneCapture(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableSubLevelTransitionWithSceneCapture>(builder.EndTable());
	}

	public IEnableSubLevelTransitionWithSceneCaptureT UnPack()
	{
		IEnableSubLevelTransitionWithSceneCaptureT enableSubLevelTransitionWithSceneCaptureT = new IEnableSubLevelTransitionWithSceneCaptureT();
		UnPackTo(enableSubLevelTransitionWithSceneCaptureT);
		return enableSubLevelTransitionWithSceneCaptureT;
	}

	public void UnPackTo(IEnableSubLevelTransitionWithSceneCaptureT _o)
	{
		_o.Type = Type;
		_o.SceneCaptureEffect = SceneCaptureEffect;
		_o.ScreenEffect = ScreenEffect;
		_o.ScreenEffectLoop = ScreenEffectLoop;
		_o.DelayTime = DelayTime;
		_o.IsAllowInput = IsAllowInput;
		_o.NullMask = NullMask;
	}

	public static Offset<IEnableSubLevelTransitionWithSceneCapture> Pack(FlatBufferBuilder builder, IEnableSubLevelTransitionWithSceneCaptureT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset sceneCaptureEffectOffset = ((_o.SceneCaptureEffect == null) ? default(StringOffset) : builder.CreateString(_o.SceneCaptureEffect));
		StringOffset screenEffectOffset = ((_o.ScreenEffect == null) ? default(StringOffset) : builder.CreateString(_o.ScreenEffect));
		StringOffset screenEffectLoopOffset = ((_o.ScreenEffectLoop == null) ? default(StringOffset) : builder.CreateString(_o.ScreenEffectLoop));
		return CreateIEnableSubLevelTransitionWithSceneCapture(builder, _o.Type, sceneCaptureEffectOffset, screenEffectOffset, screenEffectLoopOffset, _o.DelayTime, _o.IsAllowInput, _o.NullMask);
	}
}
