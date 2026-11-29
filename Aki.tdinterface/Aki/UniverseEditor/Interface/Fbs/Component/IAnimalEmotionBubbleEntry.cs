using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAnimalEmotionBubbleEntry : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string MontagePath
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

	public string EmotionName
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

	public static IAnimalEmotionBubbleEntry GetRootAsIAnimalEmotionBubbleEntry(ByteBuffer _bb)
	{
		return GetRootAsIAnimalEmotionBubbleEntry(_bb, default);
	}

	public static IAnimalEmotionBubbleEntry GetRootAsIAnimalEmotionBubbleEntry(ByteBuffer _bb, IAnimalEmotionBubbleEntry obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAnimalEmotionBubbleEntry __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMontagePathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetMontagePathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetEmotionNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEmotionNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IAnimalEmotionBubbleEntry> CreateIAnimalEmotionBubbleEntry(FlatBufferBuilder builder, StringOffset MontagePathOffset = default(StringOffset), StringOffset EmotionNameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEmotionName(builder, EmotionNameOffset);
		AddMontagePath(builder, MontagePathOffset);
		return EndIAnimalEmotionBubbleEntry(builder);
	}

	public static void StartIAnimalEmotionBubbleEntry(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMontagePath(FlatBufferBuilder builder, StringOffset montagePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, montagePathOffset.Value, 0);
	}

	public static void AddEmotionName(FlatBufferBuilder builder, StringOffset emotionNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, emotionNameOffset.Value, 0);
	}

	public static Offset<IAnimalEmotionBubbleEntry> EndIAnimalEmotionBubbleEntry(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAnimalEmotionBubbleEntry>(builder.EndTable());
	}

	public IAnimalEmotionBubbleEntryT UnPack()
	{
		IAnimalEmotionBubbleEntryT animalEmotionBubbleEntryT = new IAnimalEmotionBubbleEntryT();
		UnPackTo(animalEmotionBubbleEntryT);
		return animalEmotionBubbleEntryT;
	}

	public void UnPackTo(IAnimalEmotionBubbleEntryT _o)
	{
		_o.MontagePath = MontagePath;
		_o.EmotionName = EmotionName;
	}

	public static Offset<IAnimalEmotionBubbleEntry> Pack(FlatBufferBuilder builder, IAnimalEmotionBubbleEntryT _o)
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
		StringOffset montagePathOffset = ((_o.MontagePath == null) ? default(StringOffset) : builder.CreateString(_o.MontagePath));
		StringOffset emotionNameOffset = ((_o.EmotionName == null) ? default(StringOffset) : builder.CreateString(_o.EmotionName));
		return CreateIAnimalEmotionBubbleEntry(builder, montagePathOffset, emotionNameOffset);
	}
}
