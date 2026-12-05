using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAnimalComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsStare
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

	public int AnimalAttackRange
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MoveRange
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool UseRangeComponentAsMoveRange
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool CanKillSelf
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

	public bool PlayDeathAnimOnDestroy
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ICollectAnimalConfig? SpecialAnimalConfig
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ICollectAnimalConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EmotionBubbleMapLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraMovementAbilitiesLength
	{
		get
		{
			int num = __p.__offset(22);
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
			int num = __p.__offset(24);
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

	public static IAnimalComponent GetRootAsIAnimalComponent(ByteBuffer _bb)
	{
		return GetRootAsIAnimalComponent(_bb, default);
	}

	public static IAnimalComponent GetRootAsIAnimalComponent(ByteBuffer _bb, IAnimalComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAnimalComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IAnimalEmotionBubbleEntry? EmotionBubbleMap(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(IAnimalEmotionBubbleEntry).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public EExtraMovementAbility ExtraMovementAbilities(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return EExtraMovementAbility.Diving;
		}
		return (EExtraMovementAbility)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EExtraMovementAbility> GetExtraMovementAbilitiesBytes()
	{
		return __p.__vector_as_span<EExtraMovementAbility>(22, 1);
	}

	public EExtraMovementAbility[] GetExtraMovementAbilitiesArray()
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EExtraMovementAbility[] array = new EExtraMovementAbility[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EExtraMovementAbility)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<IAnimalComponent> CreateIAnimalComponent(FlatBufferBuilder builder, bool Disabled = false, bool IsStare = false, int AnimalAttackRange = 0, int MoveRange = 0, bool UseRangeComponentAsMoveRange = false, bool CanKillSelf = false, bool PlayDeathAnimOnDestroy = false, Offset<ICollectAnimalConfig> SpecialAnimalConfigOffset = default(Offset<ICollectAnimalConfig>), VectorOffset EmotionBubbleMapOffset = default(VectorOffset), VectorOffset ExtraMovementAbilitiesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddExtraMovementAbilities(builder, ExtraMovementAbilitiesOffset);
		AddEmotionBubbleMap(builder, EmotionBubbleMapOffset);
		AddSpecialAnimalConfig(builder, SpecialAnimalConfigOffset);
		AddMoveRange(builder, MoveRange);
		AddAnimalAttackRange(builder, AnimalAttackRange);
		AddNullMask(builder, NullMask);
		AddPlayDeathAnimOnDestroy(builder, PlayDeathAnimOnDestroy);
		AddCanKillSelf(builder, CanKillSelf);
		AddUseRangeComponentAsMoveRange(builder, UseRangeComponentAsMoveRange);
		AddIsStare(builder, IsStare);
		AddDisabled(builder, Disabled);
		return EndIAnimalComponent(builder);
	}

	public static void StartIAnimalComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddIsStare(FlatBufferBuilder builder, bool isStare)
	{
		builder.AddBool(1, isStare, false);
	}

	public static void AddAnimalAttackRange(FlatBufferBuilder builder, int animalAttackRange)
	{
		builder.AddInt(2, animalAttackRange, 0);
	}

	public static void AddMoveRange(FlatBufferBuilder builder, int moveRange)
	{
		builder.AddInt(3, moveRange, 0);
	}

	public static void AddUseRangeComponentAsMoveRange(FlatBufferBuilder builder, bool useRangeComponentAsMoveRange)
	{
		builder.AddBool(4, useRangeComponentAsMoveRange, false);
	}

	public static void AddCanKillSelf(FlatBufferBuilder builder, bool canKillSelf)
	{
		builder.AddBool(5, canKillSelf, false);
	}

	public static void AddPlayDeathAnimOnDestroy(FlatBufferBuilder builder, bool playDeathAnimOnDestroy)
	{
		builder.AddBool(6, playDeathAnimOnDestroy, false);
	}

	public static void AddSpecialAnimalConfig(FlatBufferBuilder builder, Offset<ICollectAnimalConfig> specialAnimalConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, specialAnimalConfigOffset.Value, 0);
	}

	public static void AddEmotionBubbleMap(FlatBufferBuilder builder, VectorOffset emotionBubbleMapOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, emotionBubbleMapOffset.Value, 0);
	}

	public static VectorOffset CreateEmotionBubbleMapVector(FlatBufferBuilder builder, Offset<IAnimalEmotionBubbleEntry>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEmotionBubbleMapVectorBlock(FlatBufferBuilder builder, Offset<IAnimalEmotionBubbleEntry>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IAnimalEmotionBubbleEntry>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEmotionBubbleMapVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IAnimalEmotionBubbleEntry>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IAnimalEmotionBubbleEntry>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEmotionBubbleMapVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IAnimalEmotionBubbleEntry>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEmotionBubbleMapVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddExtraMovementAbilities(FlatBufferBuilder builder, VectorOffset extraMovementAbilitiesOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, extraMovementAbilitiesOffset.Value, 0);
	}

	public static VectorOffset CreateExtraMovementAbilitiesVector(FlatBufferBuilder builder, EExtraMovementAbility[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExtraMovementAbilitiesVectorBlock(FlatBufferBuilder builder, EExtraMovementAbility[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EExtraMovementAbility>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExtraMovementAbilitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<EExtraMovementAbility> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EExtraMovementAbility>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExtraMovementAbilitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EExtraMovementAbility>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExtraMovementAbilitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(10, nullMask, (byte)0);
	}

	public static Offset<IAnimalComponent> EndIAnimalComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAnimalComponent>(builder.EndTable());
	}

	public IAnimalComponentT UnPack()
	{
		IAnimalComponentT animalComponentT = new IAnimalComponentT();
		UnPackTo(animalComponentT);
		return animalComponentT;
	}

	public void UnPackTo(IAnimalComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.IsStare = IsStare;
		_o.AnimalAttackRange = AnimalAttackRange;
		_o.MoveRange = MoveRange;
		_o.UseRangeComponentAsMoveRange = UseRangeComponentAsMoveRange;
		_o.CanKillSelf = CanKillSelf;
		_o.PlayDeathAnimOnDestroy = PlayDeathAnimOnDestroy;
		_o.SpecialAnimalConfig = (SpecialAnimalConfig.HasValue ? SpecialAnimalConfig.Value.UnPack() : null);
		_o.EmotionBubbleMap = new List<IAnimalEmotionBubbleEntryT>();
		for (int i = 0; i < EmotionBubbleMapLength; i++)
		{
			_o.EmotionBubbleMap.Add(EmotionBubbleMap(i).HasValue ? EmotionBubbleMap(i).Value.UnPack() : null);
		}
		_o.ExtraMovementAbilities = new List<EExtraMovementAbility>();
		for (int j = 0; j < ExtraMovementAbilitiesLength; j++)
		{
			_o.ExtraMovementAbilities.Add(ExtraMovementAbilities(j));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IAnimalComponent> Pack(FlatBufferBuilder builder, IAnimalComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICollectAnimalConfig> specialAnimalConfigOffset = ((_o.SpecialAnimalConfig == null) ? default(Offset<ICollectAnimalConfig>) : ICollectAnimalConfig.Pack(builder, _o.SpecialAnimalConfig));
		VectorOffset emotionBubbleMapOffset = default;
		if (_o.EmotionBubbleMap != null)
		{
			Offset<IAnimalEmotionBubbleEntry>[] array = new Offset<IAnimalEmotionBubbleEntry>[_o.EmotionBubbleMap.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IAnimalEmotionBubbleEntry.Pack(builder, _o.EmotionBubbleMap[i]);
			}
			emotionBubbleMapOffset = CreateEmotionBubbleMapVector(builder, array);
		}
		VectorOffset extraMovementAbilitiesOffset = default;
		if (_o.ExtraMovementAbilities != null)
		{
			EExtraMovementAbility[] data = _o.ExtraMovementAbilities.ToArray();
			extraMovementAbilitiesOffset = CreateExtraMovementAbilitiesVector(builder, data);
		}
		return CreateIAnimalComponent(builder, _o.Disabled, _o.IsStare, _o.AnimalAttackRange, _o.MoveRange, _o.UseRangeComponentAsMoveRange, _o.CanKillSelf, _o.PlayDeathAnimOnDestroy, specialAnimalConfigOffset, emotionBubbleMapOffset, extraMovementAbilitiesOffset, _o.NullMask);
	}
}
