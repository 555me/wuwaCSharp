using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInitStateStandby : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInitStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInitStateType.Birth;
			}
			return (EInitStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int StandbyTagsLength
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

	public int EmotionBubbleIdsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ConditionsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public EAiWanderType Wander
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EAiWanderType.None;
			}
			return (EAiWanderType)__p.bb.GetUshort(num + __p.bb_pos);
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

	public static IInitStateStandby GetRootAsIInitStateStandby(ByteBuffer _bb)
	{
		return GetRootAsIInitStateStandby(_bb, default);
	}

	public static IInitStateStandby GetRootAsIInitStateStandby(ByteBuffer _bb, IInitStateStandby obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInitStateStandby __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string StandbyTags(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int EmotionBubbleIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEmotionBubbleIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetEmotionBubbleIdsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public IConditionGroup? Conditions(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IInitStateStandby> CreateIInitStateStandby(FlatBufferBuilder builder, EInitStateType Type = EInitStateType.Birth, VectorOffset StandbyTagsOffset = default(VectorOffset), VectorOffset EmotionBubbleIdsOffset = default(VectorOffset), VectorOffset ConditionsOffset = default(VectorOffset), EAiWanderType Wander = EAiWanderType.None, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddConditions(builder, ConditionsOffset);
		AddEmotionBubbleIds(builder, EmotionBubbleIdsOffset);
		AddStandbyTags(builder, StandbyTagsOffset);
		AddWander(builder, Wander);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIInitStateStandby(builder);
	}

	public static void StartIInitStateStandby(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EInitStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStandbyTags(FlatBufferBuilder builder, VectorOffset standbyTagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, standbyTagsOffset.Value, 0);
	}

	public static VectorOffset CreateStandbyTagsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStandbyTagsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStandbyTagsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStandbyTagsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStandbyTagsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEmotionBubbleIds(FlatBufferBuilder builder, VectorOffset emotionBubbleIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, emotionBubbleIdsOffset.Value, 0);
	}

	public static VectorOffset CreateEmotionBubbleIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEmotionBubbleIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEmotionBubbleIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEmotionBubbleIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEmotionBubbleIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddConditions(FlatBufferBuilder builder, VectorOffset conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, conditionsOffset.Value, 0);
	}

	public static VectorOffset CreateConditionsVector(FlatBufferBuilder builder, Offset<IConditionGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, Offset<IConditionGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddWander(FlatBufferBuilder builder, EAiWanderType wander)
	{
		builder.AddUshort(4, (ushort)wander, (ushort)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IInitStateStandby> EndIInitStateStandby(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInitStateStandby>(builder.EndTable());
	}

	public IInitStateStandbyT UnPack()
	{
		IInitStateStandbyT initStateStandbyT = new IInitStateStandbyT();
		UnPackTo(initStateStandbyT);
		return initStateStandbyT;
	}

	public void UnPackTo(IInitStateStandbyT _o)
	{
		_o.Type = Type;
		_o.StandbyTags = new List<string>();
		for (int i = 0; i < StandbyTagsLength; i++)
		{
			_o.StandbyTags.Add(StandbyTags(i));
		}
		_o.EmotionBubbleIds = new List<int>();
		for (int j = 0; j < EmotionBubbleIdsLength; j++)
		{
			_o.EmotionBubbleIds.Add(EmotionBubbleIds(j));
		}
		_o.Conditions = new List<IConditionGroupT>();
		for (int k = 0; k < ConditionsLength; k++)
		{
			_o.Conditions.Add(Conditions(k).HasValue ? Conditions(k).Value.UnPack() : null);
		}
		_o.Wander = Wander;
		_o.NullMask = NullMask;
	}

	public static Offset<IInitStateStandby> Pack(FlatBufferBuilder builder, IInitStateStandbyT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset standbyTagsOffset = default;
		if (_o.StandbyTags != null)
		{
			StringOffset[] array = new StringOffset[_o.StandbyTags.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.StandbyTags[i]);
			}
			standbyTagsOffset = CreateStandbyTagsVector(builder, array);
		}
		VectorOffset emotionBubbleIdsOffset = default;
		if (_o.EmotionBubbleIds != null)
		{
			int[] data = _o.EmotionBubbleIds.ToArray();
			emotionBubbleIdsOffset = CreateEmotionBubbleIdsVector(builder, data);
		}
		VectorOffset conditionsOffset = default;
		if (_o.Conditions != null)
		{
			Offset<IConditionGroup>[] array2 = new Offset<IConditionGroup>[_o.Conditions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IConditionGroup.Pack(builder, _o.Conditions[j]);
			}
			conditionsOffset = CreateConditionsVector(builder, array2);
		}
		return CreateIInitStateStandby(builder, _o.Type, standbyTagsOffset, emotionBubbleIdsOffset, conditionsOffset, _o.Wander, _o.NullMask);
	}
}
