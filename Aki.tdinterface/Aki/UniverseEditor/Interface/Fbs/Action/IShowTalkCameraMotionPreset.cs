using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowTalkCameraMotionPreset : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowTalkCameraMotionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowTalkCameraMotionType.Preset;
			}
			return (EShowTalkCameraMotionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Sequence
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

	public IFlowCameraShake? CamShake
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowCameraShake).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IShowTalkCameraMotionPreset GetRootAsIShowTalkCameraMotionPreset(ByteBuffer _bb)
	{
		return GetRootAsIShowTalkCameraMotionPreset(_bb, default);
	}

	public static IShowTalkCameraMotionPreset GetRootAsIShowTalkCameraMotionPreset(ByteBuffer _bb, IShowTalkCameraMotionPreset obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTalkCameraMotionPreset __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSequenceBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSequenceArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IShowTalkCameraMotionPreset> CreateIShowTalkCameraMotionPreset(FlatBufferBuilder builder, EShowTalkCameraMotionType Type = EShowTalkCameraMotionType.Preset, StringOffset SequenceOffset = default(StringOffset), Offset<IFlowCameraShake> CamShakeOffset = default(Offset<IFlowCameraShake>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCamShake(builder, CamShakeOffset);
		AddSequence(builder, SequenceOffset);
		AddType(builder, Type);
		return EndIShowTalkCameraMotionPreset(builder);
	}

	public static void StartIShowTalkCameraMotionPreset(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EShowTalkCameraMotionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSequence(FlatBufferBuilder builder, StringOffset sequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, sequenceOffset.Value, 0);
	}

	public static void AddCamShake(FlatBufferBuilder builder, Offset<IFlowCameraShake> camShakeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, camShakeOffset.Value, 0);
	}

	public static Offset<IShowTalkCameraMotionPreset> EndIShowTalkCameraMotionPreset(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTalkCameraMotionPreset>(builder.EndTable());
	}

	public IShowTalkCameraMotionPresetT UnPack()
	{
		IShowTalkCameraMotionPresetT showTalkCameraMotionPresetT = new IShowTalkCameraMotionPresetT();
		UnPackTo(showTalkCameraMotionPresetT);
		return showTalkCameraMotionPresetT;
	}

	public void UnPackTo(IShowTalkCameraMotionPresetT _o)
	{
		_o.Type = Type;
		_o.Sequence = Sequence;
		_o.CamShake = (CamShake.HasValue ? CamShake.Value.UnPack() : null);
	}

	public static Offset<IShowTalkCameraMotionPreset> Pack(FlatBufferBuilder builder, IShowTalkCameraMotionPresetT _o)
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
		StringOffset sequenceOffset = ((_o.Sequence == null) ? default(StringOffset) : builder.CreateString(_o.Sequence));
		Offset<IFlowCameraShake> camShakeOffset = ((_o.CamShake == null) ? default(Offset<IFlowCameraShake>) : IFlowCameraShake.Pack(builder, _o.CamShake));
		return CreateIShowTalkCameraMotionPreset(builder, _o.Type, sequenceOffset, camShakeOffset);
	}
}
