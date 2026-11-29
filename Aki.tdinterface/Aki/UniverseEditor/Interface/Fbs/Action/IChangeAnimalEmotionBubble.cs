using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeAnimalEmotionBubble : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExecClientBattleActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExecClientBattleActionType.SendTagEventToControlCharacter;
			}
			return (EExecClientBattleActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AnimalEntityIdsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string MontagePath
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

	public string EmotionName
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

	public static IChangeAnimalEmotionBubble GetRootAsIChangeAnimalEmotionBubble(ByteBuffer _bb)
	{
		return GetRootAsIChangeAnimalEmotionBubble(_bb, default);
	}

	public static IChangeAnimalEmotionBubble GetRootAsIChangeAnimalEmotionBubble(ByteBuffer _bb, IChangeAnimalEmotionBubble obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeAnimalEmotionBubble __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int AnimalEntityIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAnimalEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetAnimalEntityIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public Span<byte> GetMontagePathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetMontagePathArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetEmotionNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetEmotionNameArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IChangeAnimalEmotionBubble> CreateIChangeAnimalEmotionBubble(FlatBufferBuilder builder, EExecClientBattleActionType Type = EExecClientBattleActionType.SendTagEventToControlCharacter, VectorOffset AnimalEntityIdsOffset = default(VectorOffset), StringOffset MontagePathOffset = default(StringOffset), StringOffset EmotionNameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEmotionName(builder, EmotionNameOffset);
		AddMontagePath(builder, MontagePathOffset);
		AddAnimalEntityIds(builder, AnimalEntityIdsOffset);
		AddType(builder, Type);
		return EndIChangeAnimalEmotionBubble(builder);
	}

	public static void StartIChangeAnimalEmotionBubble(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EExecClientBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAnimalEntityIds(FlatBufferBuilder builder, VectorOffset animalEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, animalEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateAnimalEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAnimalEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAnimalEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAnimalEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAnimalEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddMontagePath(FlatBufferBuilder builder, StringOffset montagePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, montagePathOffset.Value, 0);
	}

	public static void AddEmotionName(FlatBufferBuilder builder, StringOffset emotionNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, emotionNameOffset.Value, 0);
	}

	public static Offset<IChangeAnimalEmotionBubble> EndIChangeAnimalEmotionBubble(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeAnimalEmotionBubble>(builder.EndTable());
	}

	public IChangeAnimalEmotionBubbleT UnPack()
	{
		IChangeAnimalEmotionBubbleT changeAnimalEmotionBubbleT = new IChangeAnimalEmotionBubbleT();
		UnPackTo(changeAnimalEmotionBubbleT);
		return changeAnimalEmotionBubbleT;
	}

	public void UnPackTo(IChangeAnimalEmotionBubbleT _o)
	{
		_o.Type = Type;
		_o.AnimalEntityIds = new List<int>();
		for (int i = 0; i < AnimalEntityIdsLength; i++)
		{
			_o.AnimalEntityIds.Add(AnimalEntityIds(i));
		}
		_o.MontagePath = MontagePath;
		_o.EmotionName = EmotionName;
	}

	public static Offset<IChangeAnimalEmotionBubble> Pack(FlatBufferBuilder builder, IChangeAnimalEmotionBubbleT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset animalEntityIdsOffset = default;
		if (_o.AnimalEntityIds != null)
		{
			int[] data = _o.AnimalEntityIds.ToArray();
			animalEntityIdsOffset = CreateAnimalEntityIdsVector(builder, data);
		}
		StringOffset montagePathOffset = ((_o.MontagePath == null) ? default(StringOffset) : builder.CreateString(_o.MontagePath));
		StringOffset emotionNameOffset = ((_o.EmotionName == null) ? default(StringOffset) : builder.CreateString(_o.EmotionName));
		return CreateIChangeAnimalEmotionBubble(builder, _o.Type, animalEntityIdsOffset, montagePathOffset, emotionNameOffset);
	}
}
