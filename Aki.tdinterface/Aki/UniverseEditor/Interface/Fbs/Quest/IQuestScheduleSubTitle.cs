using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleSubTitle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidTitle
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

	public TQuestSchedule QuestScheduleTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TQuestSchedule.NONE;
			}
			return (TQuestSchedule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? ShowConditions
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CustomIcon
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

	public IProgressBar? ProgressBar
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IProgressBar).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ConditionTextLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool BlankTitleStillShow
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int CustomPlaceholderBindingProgressListLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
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

	public static IQuestScheduleSubTitle GetRootAsIQuestScheduleSubTitle(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleSubTitle(_bb, default);
	}

	public static IQuestScheduleSubTitle GetRootAsIQuestScheduleSubTitle(ByteBuffer _bb, IQuestScheduleSubTitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleSubTitle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidTitleBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTidTitleArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? QuestScheduleType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IQuestScheduleBtTreeVar QuestScheduleTypeAsIQuestScheduleBtTreeVar()
	{
		return this.QuestScheduleType<IQuestScheduleBtTreeVar>().Value;
	}

	public IQuestScheduleChildQuestCompleted QuestScheduleTypeAsIQuestScheduleChildQuestCompleted()
	{
		return this.QuestScheduleType<IQuestScheduleChildQuestCompleted>().Value;
	}

	public IQuestScheduleChildQuestCompletedCount QuestScheduleTypeAsIQuestScheduleChildQuestCompletedCount()
	{
		return this.QuestScheduleType<IQuestScheduleChildQuestCompletedCount>().Value;
	}

	public IQuestScheduleDistanceValue QuestScheduleTypeAsIQuestScheduleDistanceValue()
	{
		return this.QuestScheduleType<IQuestScheduleDistanceValue>().Value;
	}

	public IQuestScheduleEntityHP QuestScheduleTypeAsIQuestScheduleEntityHP()
	{
		return this.QuestScheduleType<IQuestScheduleEntityHP>().Value;
	}

	public IQuestScheduleMeetCondition QuestScheduleTypeAsIQuestScheduleMeetCondition()
	{
		return this.QuestScheduleType<IQuestScheduleMeetCondition>().Value;
	}

	public IQuestScheduleMultiBtTreeVar QuestScheduleTypeAsIQuestScheduleMultiBtTreeVar()
	{
		return this.QuestScheduleType<IQuestScheduleMultiBtTreeVar>().Value;
	}

	public IQuestScheduleNone QuestScheduleTypeAsIQuestScheduleNone()
	{
		return this.QuestScheduleType<IQuestScheduleNone>().Value;
	}

	public IQuestScheduleProgressValue QuestScheduleTypeAsIQuestScheduleProgressValue()
	{
		return this.QuestScheduleType<IQuestScheduleProgressValue>().Value;
	}

	public IQuestScheduleRoleTowerChallengeTitle QuestScheduleTypeAsIQuestScheduleRoleTowerChallengeTitle()
	{
		return this.QuestScheduleType<IQuestScheduleRoleTowerChallengeTitle>().Value;
	}

	public IQuestScheduleScore QuestScheduleTypeAsIQuestScheduleScore()
	{
		return this.QuestScheduleType<IQuestScheduleScore>().Value;
	}

	public IQuestScheduleTimeLeft QuestScheduleTypeAsIQuestScheduleTimeLeft()
	{
		return this.QuestScheduleType<IQuestScheduleTimeLeft>().Value;
	}

	public IQuestScheduleTowerChallengeTitle QuestScheduleTypeAsIQuestScheduleTowerChallengeTitle()
	{
		return this.QuestScheduleType<IQuestScheduleTowerChallengeTitle>().Value;
	}

	public IConditionText? ConditionText(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionText).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ICustomPlaceholderBindingProgress? CustomPlaceholderBindingProgressList(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(ICustomPlaceholderBindingProgress).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IQuestScheduleSubTitle> CreateIQuestScheduleSubTitle(FlatBufferBuilder builder, StringOffset TidTitleOffset = default(StringOffset), TQuestSchedule QuestScheduleType_type = TQuestSchedule.NONE, int QuestScheduleTypeOffset = 0, Offset<IConditionGroup> ShowConditionsOffset = default(Offset<IConditionGroup>), int CustomIcon = 0, Offset<IProgressBar> ProgressBarOffset = default(Offset<IProgressBar>), VectorOffset ConditionTextOffset = default(VectorOffset), bool BlankTitleStillShow = false, VectorOffset CustomPlaceholderBindingProgressListOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddCustomPlaceholderBindingProgressList(builder, CustomPlaceholderBindingProgressListOffset);
		AddConditionText(builder, ConditionTextOffset);
		AddProgressBar(builder, ProgressBarOffset);
		AddCustomIcon(builder, CustomIcon);
		AddShowConditions(builder, ShowConditionsOffset);
		AddQuestScheduleType(builder, QuestScheduleTypeOffset);
		AddTidTitle(builder, TidTitleOffset);
		AddNullMask(builder, NullMask);
		AddBlankTitleStillShow(builder, BlankTitleStillShow);
		AddQuestScheduleTypeType(builder, QuestScheduleType_type);
		return EndIQuestScheduleSubTitle(builder);
	}

	public static void StartIQuestScheduleSubTitle(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddTidTitle(FlatBufferBuilder builder, StringOffset tidTitleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tidTitleOffset.Value, 0);
	}

	public static void AddQuestScheduleTypeType(FlatBufferBuilder builder, TQuestSchedule questScheduleTypeType)
	{
		builder.AddByte(1, (byte)questScheduleTypeType, (byte)0);
	}

	public static void AddQuestScheduleType(FlatBufferBuilder builder, int questScheduleTypeOffset)
	{
		builder.AddOffset(2, questScheduleTypeOffset, 0);
	}

	public static void AddShowConditions(FlatBufferBuilder builder, Offset<IConditionGroup> showConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, showConditionsOffset.Value, 0);
	}

	public static void AddCustomIcon(FlatBufferBuilder builder, int customIcon)
	{
		builder.AddInt(4, customIcon, 0);
	}

	public static void AddProgressBar(FlatBufferBuilder builder, Offset<IProgressBar> progressBarOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, progressBarOffset.Value, 0);
	}

	public static void AddConditionText(FlatBufferBuilder builder, VectorOffset conditionTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, conditionTextOffset.Value, 0);
	}

	public static VectorOffset CreateConditionTextVector(FlatBufferBuilder builder, Offset<IConditionText>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionTextVectorBlock(FlatBufferBuilder builder, Offset<IConditionText>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionText>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionTextVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionText>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionText>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionTextVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionText>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionTextVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddBlankTitleStillShow(FlatBufferBuilder builder, bool blankTitleStillShow)
	{
		builder.AddBool(7, blankTitleStillShow, false);
	}

	public static void AddCustomPlaceholderBindingProgressList(FlatBufferBuilder builder, VectorOffset customPlaceholderBindingProgressListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, customPlaceholderBindingProgressListOffset.Value, 0);
	}

	public static VectorOffset CreateCustomPlaceholderBindingProgressListVector(FlatBufferBuilder builder, Offset<ICustomPlaceholderBindingProgress>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCustomPlaceholderBindingProgressListVectorBlock(FlatBufferBuilder builder, Offset<ICustomPlaceholderBindingProgress>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICustomPlaceholderBindingProgress>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCustomPlaceholderBindingProgressListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICustomPlaceholderBindingProgress>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICustomPlaceholderBindingProgress>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCustomPlaceholderBindingProgressListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICustomPlaceholderBindingProgress>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCustomPlaceholderBindingProgressListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IQuestScheduleSubTitle> EndIQuestScheduleSubTitle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestScheduleSubTitle>(builder.EndTable());
	}

	public IQuestScheduleSubTitleT UnPack()
	{
		IQuestScheduleSubTitleT questScheduleSubTitleT = new IQuestScheduleSubTitleT();
		UnPackTo(questScheduleSubTitleT);
		return questScheduleSubTitleT;
	}

	public void UnPackTo(IQuestScheduleSubTitleT _o)
	{
		_o.TidTitle = TidTitle;
		_o.QuestScheduleType = new TQuestScheduleUnion();
		_o.QuestScheduleType.Type = QuestScheduleTypeType;
		switch (QuestScheduleTypeType)
		{
		case TQuestSchedule.IQuestScheduleBtTreeVar:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleBtTreeVar>().HasValue ? this.QuestScheduleType<IQuestScheduleBtTreeVar>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleChildQuestCompleted:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleChildQuestCompleted>().HasValue ? this.QuestScheduleType<IQuestScheduleChildQuestCompleted>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleChildQuestCompletedCount:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleChildQuestCompletedCount>().HasValue ? this.QuestScheduleType<IQuestScheduleChildQuestCompletedCount>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleDistanceValue:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleDistanceValue>().HasValue ? this.QuestScheduleType<IQuestScheduleDistanceValue>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleEntityHP:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleEntityHP>().HasValue ? this.QuestScheduleType<IQuestScheduleEntityHP>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleMeetCondition:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleMeetCondition>().HasValue ? this.QuestScheduleType<IQuestScheduleMeetCondition>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleMultiBtTreeVar:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleMultiBtTreeVar>().HasValue ? this.QuestScheduleType<IQuestScheduleMultiBtTreeVar>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleNone:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleNone>().HasValue ? this.QuestScheduleType<IQuestScheduleNone>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleProgressValue:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleProgressValue>().HasValue ? this.QuestScheduleType<IQuestScheduleProgressValue>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleRoleTowerChallengeTitle:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleRoleTowerChallengeTitle>().HasValue ? this.QuestScheduleType<IQuestScheduleRoleTowerChallengeTitle>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleScore:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleScore>().HasValue ? this.QuestScheduleType<IQuestScheduleScore>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleTimeLeft:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleTimeLeft>().HasValue ? this.QuestScheduleType<IQuestScheduleTimeLeft>().Value.UnPack() : null);
			break;
		case TQuestSchedule.IQuestScheduleTowerChallengeTitle:
			_o.QuestScheduleType.Value = (this.QuestScheduleType<IQuestScheduleTowerChallengeTitle>().HasValue ? this.QuestScheduleType<IQuestScheduleTowerChallengeTitle>().Value.UnPack() : null);
			break;
		}
		_o.ShowConditions = (ShowConditions.HasValue ? ShowConditions.Value.UnPack() : null);
		_o.CustomIcon = CustomIcon;
		_o.ProgressBar = (ProgressBar.HasValue ? ProgressBar.Value.UnPack() : null);
		_o.ConditionText = new List<IConditionTextT>();
		for (int i = 0; i < ConditionTextLength; i++)
		{
			_o.ConditionText.Add(ConditionText(i).HasValue ? ConditionText(i).Value.UnPack() : null);
		}
		_o.BlankTitleStillShow = BlankTitleStillShow;
		_o.CustomPlaceholderBindingProgressList = new List<ICustomPlaceholderBindingProgressT>();
		for (int j = 0; j < CustomPlaceholderBindingProgressListLength; j++)
		{
			_o.CustomPlaceholderBindingProgressList.Add(CustomPlaceholderBindingProgressList(j).HasValue ? CustomPlaceholderBindingProgressList(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestScheduleSubTitle> Pack(FlatBufferBuilder builder, IQuestScheduleSubTitleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidTitleOffset = ((_o.TidTitle == null) ? default(StringOffset) : builder.CreateString(_o.TidTitle));
		TQuestSchedule questScheduleType_type = ((_o.QuestScheduleType != null) ? _o.QuestScheduleType.Type : TQuestSchedule.NONE);
		int questScheduleTypeOffset = ((_o.QuestScheduleType != null) ? TQuestScheduleUnion.Pack(builder, _o.QuestScheduleType) : 0);
		Offset<IConditionGroup> showConditionsOffset = ((_o.ShowConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.ShowConditions));
		Offset<IProgressBar> progressBarOffset = ((_o.ProgressBar == null) ? default(Offset<IProgressBar>) : IProgressBar.Pack(builder, _o.ProgressBar));
		VectorOffset conditionTextOffset = default;
		if (_o.ConditionText != null)
		{
			Offset<IConditionText>[] array = new Offset<IConditionText>[_o.ConditionText.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IConditionText.Pack(builder, _o.ConditionText[i]);
			}
			conditionTextOffset = CreateConditionTextVector(builder, array);
		}
		VectorOffset customPlaceholderBindingProgressListOffset = default;
		if (_o.CustomPlaceholderBindingProgressList != null)
		{
			Offset<ICustomPlaceholderBindingProgress>[] array2 = new Offset<ICustomPlaceholderBindingProgress>[_o.CustomPlaceholderBindingProgressList.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = ICustomPlaceholderBindingProgress.Pack(builder, _o.CustomPlaceholderBindingProgressList[j]);
			}
			customPlaceholderBindingProgressListOffset = CreateCustomPlaceholderBindingProgressListVector(builder, array2);
		}
		return CreateIQuestScheduleSubTitle(builder, tidTitleOffset, questScheduleType_type, questScheduleTypeOffset, showConditionsOffset, _o.CustomIcon, progressBarOffset, conditionTextOffset, _o.BlankTitleStillShow, customPlaceholderBindingProgressListOffset, _o.NullMask);
	}
}
