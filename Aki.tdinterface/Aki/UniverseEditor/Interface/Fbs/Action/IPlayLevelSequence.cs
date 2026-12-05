using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayLevelSequence : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string LevelSequencePath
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

	public bool IsEnableCenterOffset
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool KeepUI
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Mark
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

	public TPlayMode PlayMode
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TPlayMode.direct;
			}
			return (TPlayMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ILoopRange? LoopRange
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ILoopRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TLevelSequenceTransition IntroType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return TLevelSequenceTransition.NONE;
			}
			return (TLevelSequenceTransition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TLevelSequenceTransition OutroType
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return TLevelSequenceTransition.NONE;
			}
			return (TLevelSequenceTransition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Rate
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IEaseData? RateEase
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(IEaseData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsPlayOnTeleport
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsCarryCharacter
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IFloatingSubtitleLanguageDiff? PreprocessOperation
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return default(IFloatingSubtitleLanguageDiff).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(34);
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

	public static IPlayLevelSequence GetRootAsIPlayLevelSequence(ByteBuffer _bb)
	{
		return GetRootAsIPlayLevelSequence(_bb, default);
	}

	public static IPlayLevelSequence GetRootAsIPlayLevelSequence(ByteBuffer _bb, IPlayLevelSequence obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayLevelSequence __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLevelSequencePathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetLevelSequencePathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetMarkBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetMarkArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public TTable? Intro<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICameraTransition IntroAsICameraTransition()
	{
		return this.Intro<ICameraTransition>().Value;
	}

	public IMaskTransition IntroAsIMaskTransition()
	{
		return this.Intro<IMaskTransition>().Value;
	}

	public TTable? Outro<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICameraTransition OutroAsICameraTransition()
	{
		return this.Outro<ICameraTransition>().Value;
	}

	public IMaskTransition OutroAsIMaskTransition()
	{
		return this.Outro<IMaskTransition>().Value;
	}

	public static Offset<IPlayLevelSequence> CreateIPlayLevelSequence(FlatBufferBuilder builder, StringOffset LevelSequencePathOffset = default(StringOffset), bool IsEnableCenterOffset = false, bool KeepUI = false, StringOffset MarkOffset = default(StringOffset), TPlayMode PlayMode = TPlayMode.direct, Offset<ILoopRange> LoopRangeOffset = default(Offset<ILoopRange>), TLevelSequenceTransition Intro_type = TLevelSequenceTransition.NONE, int IntroOffset = 0, TLevelSequenceTransition Outro_type = TLevelSequenceTransition.NONE, int OutroOffset = 0, float Rate = 0f, Offset<IEaseData> RateEaseOffset = default(Offset<IEaseData>), bool IsPlayOnTeleport = false, bool IsCarryCharacter = false, Offset<IFloatingSubtitleLanguageDiff> PreprocessOperationOffset = default(Offset<IFloatingSubtitleLanguageDiff>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(16);
		AddPreprocessOperation(builder, PreprocessOperationOffset);
		AddRateEase(builder, RateEaseOffset);
		AddRate(builder, Rate);
		AddOutro(builder, OutroOffset);
		AddIntro(builder, IntroOffset);
		AddLoopRange(builder, LoopRangeOffset);
		AddMark(builder, MarkOffset);
		AddLevelSequencePath(builder, LevelSequencePathOffset);
		AddNullMask(builder, NullMask);
		AddIsCarryCharacter(builder, IsCarryCharacter);
		AddIsPlayOnTeleport(builder, IsPlayOnTeleport);
		AddOutroType(builder, Outro_type);
		AddIntroType(builder, Intro_type);
		AddPlayMode(builder, PlayMode);
		AddKeepUI(builder, KeepUI);
		AddIsEnableCenterOffset(builder, IsEnableCenterOffset);
		return EndIPlayLevelSequence(builder);
	}

	public static void StartIPlayLevelSequence(FlatBufferBuilder builder)
	{
		builder.StartTable(16);
	}

	public static void AddLevelSequencePath(FlatBufferBuilder builder, StringOffset levelSequencePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, levelSequencePathOffset.Value, 0);
	}

	public static void AddIsEnableCenterOffset(FlatBufferBuilder builder, bool isEnableCenterOffset)
	{
		builder.AddBool(1, isEnableCenterOffset, false);
	}

	public static void AddKeepUI(FlatBufferBuilder builder, bool keepUI)
	{
		builder.AddBool(2, keepUI, false);
	}

	public static void AddMark(FlatBufferBuilder builder, StringOffset markOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, markOffset.Value, 0);
	}

	public static void AddPlayMode(FlatBufferBuilder builder, TPlayMode playMode)
	{
		builder.AddByte(4, (byte)playMode, (byte)0);
	}

	public static void AddLoopRange(FlatBufferBuilder builder, Offset<ILoopRange> loopRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, loopRangeOffset.Value, 0);
	}

	public static void AddIntroType(FlatBufferBuilder builder, TLevelSequenceTransition introType)
	{
		builder.AddByte(6, (byte)introType, (byte)0);
	}

	public static void AddIntro(FlatBufferBuilder builder, int introOffset)
	{
		builder.AddOffset(7, introOffset, 0);
	}

	public static void AddOutroType(FlatBufferBuilder builder, TLevelSequenceTransition outroType)
	{
		builder.AddByte(8, (byte)outroType, (byte)0);
	}

	public static void AddOutro(FlatBufferBuilder builder, int outroOffset)
	{
		builder.AddOffset(9, outroOffset, 0);
	}

	public static void AddRate(FlatBufferBuilder builder, float rate)
	{
		builder.AddFloat(10, rate, 0.0);
	}

	public static void AddRateEase(FlatBufferBuilder builder, Offset<IEaseData> rateEaseOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, rateEaseOffset.Value, 0);
	}

	public static void AddIsPlayOnTeleport(FlatBufferBuilder builder, bool isPlayOnTeleport)
	{
		builder.AddBool(12, isPlayOnTeleport, false);
	}

	public static void AddIsCarryCharacter(FlatBufferBuilder builder, bool isCarryCharacter)
	{
		builder.AddBool(13, isCarryCharacter, false);
	}

	public static void AddPreprocessOperation(FlatBufferBuilder builder, Offset<IFloatingSubtitleLanguageDiff> preprocessOperationOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, preprocessOperationOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(15, nullMask, (byte)0);
	}

	public static Offset<IPlayLevelSequence> EndIPlayLevelSequence(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayLevelSequence>(builder.EndTable());
	}

	public IPlayLevelSequenceT UnPack()
	{
		IPlayLevelSequenceT playLevelSequenceT = new IPlayLevelSequenceT();
		UnPackTo(playLevelSequenceT);
		return playLevelSequenceT;
	}

	public void UnPackTo(IPlayLevelSequenceT _o)
	{
		_o.LevelSequencePath = LevelSequencePath;
		_o.IsEnableCenterOffset = IsEnableCenterOffset;
		_o.KeepUI = KeepUI;
		_o.Mark = Mark;
		_o.PlayMode = PlayMode;
		_o.LoopRange = (LoopRange.HasValue ? LoopRange.Value.UnPack() : null);
		_o.Intro = new TLevelSequenceTransitionUnion();
		_o.Intro.Type = IntroType;
		switch (IntroType)
		{
		case TLevelSequenceTransition.ICameraTransition:
			_o.Intro.Value = (this.Intro<ICameraTransition>().HasValue ? this.Intro<ICameraTransition>().Value.UnPack() : null);
			break;
		case TLevelSequenceTransition.IMaskTransition:
			_o.Intro.Value = (this.Intro<IMaskTransition>().HasValue ? this.Intro<IMaskTransition>().Value.UnPack() : null);
			break;
		}
		_o.Outro = new TLevelSequenceTransitionUnion();
		_o.Outro.Type = OutroType;
		switch (OutroType)
		{
		case TLevelSequenceTransition.ICameraTransition:
			_o.Outro.Value = (this.Outro<ICameraTransition>().HasValue ? this.Outro<ICameraTransition>().Value.UnPack() : null);
			break;
		case TLevelSequenceTransition.IMaskTransition:
			_o.Outro.Value = (this.Outro<IMaskTransition>().HasValue ? this.Outro<IMaskTransition>().Value.UnPack() : null);
			break;
		}
		_o.Rate = Rate;
		_o.RateEase = (RateEase.HasValue ? RateEase.Value.UnPack() : null);
		_o.IsPlayOnTeleport = IsPlayOnTeleport;
		_o.IsCarryCharacter = IsCarryCharacter;
		_o.PreprocessOperation = (PreprocessOperation.HasValue ? PreprocessOperation.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayLevelSequence> Pack(FlatBufferBuilder builder, IPlayLevelSequenceT _o)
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
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset levelSequencePathOffset = ((_o.LevelSequencePath == null) ? default(StringOffset) : builder.CreateString(_o.LevelSequencePath));
		StringOffset markOffset = ((_o.Mark == null) ? default(StringOffset) : builder.CreateString(_o.Mark));
		Offset<ILoopRange> loopRangeOffset = ((_o.LoopRange == null) ? default(Offset<ILoopRange>) : ILoopRange.Pack(builder, _o.LoopRange));
		TLevelSequenceTransition intro_type = ((_o.Intro != null) ? _o.Intro.Type : TLevelSequenceTransition.NONE);
		int introOffset = ((_o.Intro != null) ? TLevelSequenceTransitionUnion.Pack(builder, _o.Intro) : 0);
		TLevelSequenceTransition outro_type = ((_o.Outro != null) ? _o.Outro.Type : TLevelSequenceTransition.NONE);
		int outroOffset = ((_o.Outro != null) ? TLevelSequenceTransitionUnion.Pack(builder, _o.Outro) : 0);
		Offset<IEaseData> rateEaseOffset = ((_o.RateEase == null) ? default(Offset<IEaseData>) : IEaseData.Pack(builder, _o.RateEase));
		Offset<IFloatingSubtitleLanguageDiff> preprocessOperationOffset = ((_o.PreprocessOperation == null) ? default(Offset<IFloatingSubtitleLanguageDiff>) : IFloatingSubtitleLanguageDiff.Pack(builder, _o.PreprocessOperation));
		return CreateIPlayLevelSequence(builder, levelSequencePathOffset, _o.IsEnableCenterOffset, _o.KeepUI, markOffset, _o.PlayMode, loopRangeOffset, intro_type, introOffset, outro_type, outroOffset, _o.Rate, rateEaseOffset, _o.IsPlayOnTeleport, _o.IsCarryCharacter, preprocessOperationOffset, _o.NullMask);
	}
}
