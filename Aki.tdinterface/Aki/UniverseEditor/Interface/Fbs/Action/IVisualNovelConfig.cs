using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelSubType VisualNovelSubType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelSubType.SolarSchool;
			}
			return (EVisualNovelSubType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool EnableReadRecord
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

	public bool EnableFastForward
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

	public bool HideControlUi
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int InitialBackgroundId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InitialAudioEventsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ISolarSchoolTime? InitialTime
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ISolarSchoolTime).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float EndFadeOutTime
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IVisualNovelConfig GetRootAsIVisualNovelConfig(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelConfig(_bb, default);
	}

	public static IVisualNovelConfig GetRootAsIVisualNovelConfig(ByteBuffer _bb, IVisualNovelConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string InitialAudioEvents(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IVisualNovelConfig> CreateIVisualNovelConfig(FlatBufferBuilder builder, EVisualNovelSubType VisualNovelSubType = EVisualNovelSubType.SolarSchool, bool EnableReadRecord = false, bool EnableFastForward = false, bool HideControlUi = false, int InitialBackgroundId = 0, VectorOffset InitialAudioEventsOffset = default(VectorOffset), Offset<ISolarSchoolTime> InitialTimeOffset = default(Offset<ISolarSchoolTime>), float EndFadeOutTime = 0f, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddEndFadeOutTime(builder, EndFadeOutTime);
		AddInitialTime(builder, InitialTimeOffset);
		AddInitialAudioEvents(builder, InitialAudioEventsOffset);
		AddInitialBackgroundId(builder, InitialBackgroundId);
		AddNullMask(builder, NullMask);
		AddHideControlUi(builder, HideControlUi);
		AddEnableFastForward(builder, EnableFastForward);
		AddEnableReadRecord(builder, EnableReadRecord);
		AddVisualNovelSubType(builder, VisualNovelSubType);
		return EndIVisualNovelConfig(builder);
	}

	public static void StartIVisualNovelConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddVisualNovelSubType(FlatBufferBuilder builder, EVisualNovelSubType visualNovelSubType)
	{
		builder.AddByte(0, (byte)visualNovelSubType, (byte)0);
	}

	public static void AddEnableReadRecord(FlatBufferBuilder builder, bool enableReadRecord)
	{
		builder.AddBool(1, enableReadRecord, false);
	}

	public static void AddEnableFastForward(FlatBufferBuilder builder, bool enableFastForward)
	{
		builder.AddBool(2, enableFastForward, false);
	}

	public static void AddHideControlUi(FlatBufferBuilder builder, bool hideControlUi)
	{
		builder.AddBool(3, hideControlUi, false);
	}

	public static void AddInitialBackgroundId(FlatBufferBuilder builder, int initialBackgroundId)
	{
		builder.AddInt(4, initialBackgroundId, 0);
	}

	public static void AddInitialAudioEvents(FlatBufferBuilder builder, VectorOffset initialAudioEventsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, initialAudioEventsOffset.Value, 0);
	}

	public static VectorOffset CreateInitialAudioEventsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInitialAudioEventsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitialAudioEventsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitialAudioEventsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInitialAudioEventsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddInitialTime(FlatBufferBuilder builder, Offset<ISolarSchoolTime> initialTimeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, initialTimeOffset.Value, 0);
	}

	public static void AddEndFadeOutTime(FlatBufferBuilder builder, float endFadeOutTime)
	{
		builder.AddFloat(7, endFadeOutTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelConfig> EndIVisualNovelConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelConfig>(builder.EndTable());
	}

	public IVisualNovelConfigT UnPack()
	{
		IVisualNovelConfigT visualNovelConfigT = new IVisualNovelConfigT();
		UnPackTo(visualNovelConfigT);
		return visualNovelConfigT;
	}

	public void UnPackTo(IVisualNovelConfigT _o)
	{
		_o.VisualNovelSubType = VisualNovelSubType;
		_o.EnableReadRecord = EnableReadRecord;
		_o.EnableFastForward = EnableFastForward;
		_o.HideControlUi = HideControlUi;
		_o.InitialBackgroundId = InitialBackgroundId;
		_o.InitialAudioEvents = new List<string>();
		for (int i = 0; i < InitialAudioEventsLength; i++)
		{
			_o.InitialAudioEvents.Add(InitialAudioEvents(i));
		}
		_o.InitialTime = (InitialTime.HasValue ? InitialTime.Value.UnPack() : null);
		_o.EndFadeOutTime = EndFadeOutTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelConfig> Pack(FlatBufferBuilder builder, IVisualNovelConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset initialAudioEventsOffset = default;
		if (_o.InitialAudioEvents != null)
		{
			StringOffset[] array = new StringOffset[_o.InitialAudioEvents.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.InitialAudioEvents[i]);
			}
			initialAudioEventsOffset = CreateInitialAudioEventsVector(builder, array);
		}
		Offset<ISolarSchoolTime> initialTimeOffset = ((_o.InitialTime == null) ? default(Offset<ISolarSchoolTime>) : ISolarSchoolTime.Pack(builder, _o.InitialTime));
		return CreateIVisualNovelConfig(builder, _o.VisualNovelSubType, _o.EnableReadRecord, _o.EnableFastForward, _o.HideControlUi, _o.InitialBackgroundId, initialAudioEventsOffset, initialTimeOffset, _o.EndFadeOutTime, _o.NullMask);
	}
}
