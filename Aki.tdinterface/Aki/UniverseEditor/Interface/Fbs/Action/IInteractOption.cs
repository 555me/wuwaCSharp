using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInteractOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Guid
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

	public TInteractOption TypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TInteractOption.NONE;
			}
			return (TInteractOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EInteractIcon Icon
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EInteractIcon.Dialog;
			}
			return (EInteractIcon)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TidContent
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVectorInfo? InteractPointOffset
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IInteractOptionConfirmBox? ConfirmBox
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IInteractOptionConfirmBox).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EInteractUniqueness UniquenessTest
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return EInteractUniqueness.Closest;
			}
			return (EInteractUniqueness)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDoInteract DoIntactType
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return EDoInteract.Direct;
			}
			return (EDoInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Range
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

	public IDurationInteract? Duration
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(IDurationInteract).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IOptionLockTip? OptionLockTip
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return default(IOptionLockTip).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int OptionLockTypeListLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OptionUnlockTypeListLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ILongPressInteractConfig? LongPressInteractConfig
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return default(ILongPressInteractConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool KeepInRecall
	{
		get
		{
			int num = __p.__offset(36);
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
			int num = __p.__offset(38);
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

	public static IInteractOption GetRootAsIInteractOption(ByteBuffer _bb)
	{
		return GetRootAsIInteractOption(_bb, default);
	}

	public static IInteractOption GetRootAsIInteractOption(ByteBuffer _bb, IInteractOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGuidBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetGuidArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? Type<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInteractActions TypeAsIInteractActions()
	{
		return this.Type<IInteractActions>().Value;
	}

	public IInteractFlow TypeAsIInteractFlow()
	{
		return this.Type<IInteractFlow>().Value;
	}

	public Span<byte> GetTidContentBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTidContentArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public EOptionLockType OptionLockTypeList(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return EOptionLockType.OnMotor;
		}
		return (EOptionLockType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EOptionLockType> GetOptionLockTypeListBytes()
	{
		return __p.__vector_as_span<EOptionLockType>(30, 1);
	}

	public EOptionLockType[] GetOptionLockTypeListArray()
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EOptionLockType[] array = new EOptionLockType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EOptionLockType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public EOptionUnlockType OptionUnlockTypeList(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return EOptionUnlockType.OnMecha;
		}
		return (EOptionUnlockType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EOptionUnlockType> GetOptionUnlockTypeListBytes()
	{
		return __p.__vector_as_span<EOptionUnlockType>(32, 1);
	}

	public EOptionUnlockType[] GetOptionUnlockTypeListArray()
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EOptionUnlockType[] array = new EOptionUnlockType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EOptionUnlockType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<IInteractOption> CreateIInteractOption(FlatBufferBuilder builder, StringOffset GuidOffset = default(StringOffset), TInteractOption Type_type = TInteractOption.NONE, int TypeOffset = 0, EInteractIcon Icon = EInteractIcon.Dialog, StringOffset TidContentOffset = default(StringOffset), Offset<IVectorInfo> InteractPointOffsetOffset = default(Offset<IVectorInfo>), Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), Offset<IInteractOptionConfirmBox> ConfirmBoxOffset = default(Offset<IInteractOptionConfirmBox>), EInteractUniqueness UniquenessTest = EInteractUniqueness.Closest, EDoInteract DoIntactType = EDoInteract.Direct, float Range = 0f, Offset<IDurationInteract> DurationOffset = default(Offset<IDurationInteract>), Offset<IOptionLockTip> OptionLockTipOffset = default(Offset<IOptionLockTip>), VectorOffset OptionLockTypeListOffset = default(VectorOffset), VectorOffset OptionUnlockTypeListOffset = default(VectorOffset), Offset<ILongPressInteractConfig> LongPressInteractConfigOffset = default(Offset<ILongPressInteractConfig>), bool KeepInRecall = false, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(18);
		AddLongPressInteractConfig(builder, LongPressInteractConfigOffset);
		AddOptionUnlockTypeList(builder, OptionUnlockTypeListOffset);
		AddOptionLockTypeList(builder, OptionLockTypeListOffset);
		AddOptionLockTip(builder, OptionLockTipOffset);
		AddDuration(builder, DurationOffset);
		AddRange(builder, Range);
		AddConfirmBox(builder, ConfirmBoxOffset);
		AddCondition(builder, ConditionOffset);
		AddInteractPointOffset(builder, InteractPointOffsetOffset);
		AddTidContent(builder, TidContentOffset);
		AddType(builder, TypeOffset);
		AddGuid(builder, GuidOffset);
		AddNullMask(builder, NullMask);
		AddKeepInRecall(builder, KeepInRecall);
		AddDoIntactType(builder, DoIntactType);
		AddUniquenessTest(builder, UniquenessTest);
		AddIcon(builder, Icon);
		AddTypeType(builder, Type_type);
		return EndIInteractOption(builder);
	}

	public static void StartIInteractOption(FlatBufferBuilder builder)
	{
		builder.StartTable(18);
	}

	public static void AddGuid(FlatBufferBuilder builder, StringOffset guidOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, guidOffset.Value, 0);
	}

	public static void AddTypeType(FlatBufferBuilder builder, TInteractOption typeType)
	{
		builder.AddByte(1, (byte)typeType, (byte)0);
	}

	public static void AddType(FlatBufferBuilder builder, int typeOffset)
	{
		builder.AddOffset(2, typeOffset, 0);
	}

	public static void AddIcon(FlatBufferBuilder builder, EInteractIcon icon)
	{
		builder.AddByte(3, (byte)icon, (byte)0);
	}

	public static void AddTidContent(FlatBufferBuilder builder, StringOffset tidContentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, tidContentOffset.Value, 0);
	}

	public static void AddInteractPointOffset(FlatBufferBuilder builder, Offset<IVectorInfo> interactPointOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, interactPointOffsetOffset.Value, 0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, conditionOffset.Value, 0);
	}

	public static void AddConfirmBox(FlatBufferBuilder builder, Offset<IInteractOptionConfirmBox> confirmBoxOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, confirmBoxOffset.Value, 0);
	}

	public static void AddUniquenessTest(FlatBufferBuilder builder, EInteractUniqueness uniquenessTest)
	{
		builder.AddByte(8, (byte)uniquenessTest, (byte)0);
	}

	public static void AddDoIntactType(FlatBufferBuilder builder, EDoInteract doIntactType)
	{
		builder.AddByte(9, (byte)doIntactType, (byte)0);
	}

	public static void AddRange(FlatBufferBuilder builder, float range)
	{
		builder.AddFloat(10, range, 0.0);
	}

	public static void AddDuration(FlatBufferBuilder builder, Offset<IDurationInteract> durationOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, durationOffset.Value, 0);
	}

	public static void AddOptionLockTip(FlatBufferBuilder builder, Offset<IOptionLockTip> optionLockTipOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, optionLockTipOffset.Value, 0);
	}

	public static void AddOptionLockTypeList(FlatBufferBuilder builder, VectorOffset optionLockTypeListOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, optionLockTypeListOffset.Value, 0);
	}

	public static VectorOffset CreateOptionLockTypeListVector(FlatBufferBuilder builder, EOptionLockType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionLockTypeListVectorBlock(FlatBufferBuilder builder, EOptionLockType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EOptionLockType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionLockTypeListVectorBlock(FlatBufferBuilder builder, ArraySegment<EOptionLockType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EOptionLockType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionLockTypeListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EOptionLockType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOptionLockTypeListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddOptionUnlockTypeList(FlatBufferBuilder builder, VectorOffset optionUnlockTypeListOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, optionUnlockTypeListOffset.Value, 0);
	}

	public static VectorOffset CreateOptionUnlockTypeListVector(FlatBufferBuilder builder, EOptionUnlockType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionUnlockTypeListVectorBlock(FlatBufferBuilder builder, EOptionUnlockType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EOptionUnlockType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionUnlockTypeListVectorBlock(FlatBufferBuilder builder, ArraySegment<EOptionUnlockType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EOptionUnlockType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionUnlockTypeListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EOptionUnlockType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOptionUnlockTypeListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddLongPressInteractConfig(FlatBufferBuilder builder, Offset<ILongPressInteractConfig> longPressInteractConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, longPressInteractConfigOffset.Value, 0);
	}

	public static void AddKeepInRecall(FlatBufferBuilder builder, bool keepInRecall)
	{
		builder.AddBool(16, keepInRecall, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(17, nullMask, (byte)0);
	}

	public static Offset<IInteractOption> EndIInteractOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractOption>(builder.EndTable());
	}

	public IInteractOptionT UnPack()
	{
		IInteractOptionT interactOptionT = new IInteractOptionT();
		UnPackTo(interactOptionT);
		return interactOptionT;
	}

	public void UnPackTo(IInteractOptionT _o)
	{
		_o.Guid = Guid;
		_o.Type = new TInteractOptionUnion();
		_o.Type.Type = TypeType;
		switch (TypeType)
		{
		case TInteractOption.IInteractActions:
			_o.Type.Value = (this.Type<IInteractActions>().HasValue ? this.Type<IInteractActions>().Value.UnPack() : null);
			break;
		case TInteractOption.IInteractFlow:
			_o.Type.Value = (this.Type<IInteractFlow>().HasValue ? this.Type<IInteractFlow>().Value.UnPack() : null);
			break;
		}
		_o.Icon = Icon;
		_o.TidContent = TidContent;
		_o.InteractPointOffset = (InteractPointOffset.HasValue ? InteractPointOffset.Value.UnPack() : null);
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.ConfirmBox = (ConfirmBox.HasValue ? ConfirmBox.Value.UnPack() : null);
		_o.UniquenessTest = UniquenessTest;
		_o.DoIntactType = DoIntactType;
		_o.Range = Range;
		_o.Duration = (Duration.HasValue ? Duration.Value.UnPack() : null);
		_o.OptionLockTip = (OptionLockTip.HasValue ? OptionLockTip.Value.UnPack() : null);
		_o.OptionLockTypeList = new List<EOptionLockType>();
		for (int i = 0; i < OptionLockTypeListLength; i++)
		{
			_o.OptionLockTypeList.Add(OptionLockTypeList(i));
		}
		_o.OptionUnlockTypeList = new List<EOptionUnlockType>();
		for (int j = 0; j < OptionUnlockTypeListLength; j++)
		{
			_o.OptionUnlockTypeList.Add(OptionUnlockTypeList(j));
		}
		_o.LongPressInteractConfig = (LongPressInteractConfig.HasValue ? LongPressInteractConfig.Value.UnPack() : null);
		_o.KeepInRecall = KeepInRecall;
		_o.NullMask = NullMask;
	}

	public static Offset<IInteractOption> Pack(FlatBufferBuilder builder, IInteractOptionT _o)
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
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset guidOffset = ((_o.Guid == null) ? default(StringOffset) : builder.CreateString(_o.Guid));
		TInteractOption type_type = ((_o.Type != null) ? _o.Type.Type : TInteractOption.NONE);
		int typeOffset = ((_o.Type != null) ? TInteractOptionUnion.Pack(builder, _o.Type) : 0);
		StringOffset tidContentOffset = ((_o.TidContent == null) ? default(StringOffset) : builder.CreateString(_o.TidContent));
		Offset<IVectorInfo> interactPointOffsetOffset = ((_o.InteractPointOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.InteractPointOffset));
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		Offset<IInteractOptionConfirmBox> confirmBoxOffset = ((_o.ConfirmBox == null) ? default(Offset<IInteractOptionConfirmBox>) : IInteractOptionConfirmBox.Pack(builder, _o.ConfirmBox));
		Offset<IDurationInteract> durationOffset = ((_o.Duration == null) ? default(Offset<IDurationInteract>) : IDurationInteract.Pack(builder, _o.Duration));
		Offset<IOptionLockTip> optionLockTipOffset = ((_o.OptionLockTip == null) ? default(Offset<IOptionLockTip>) : IOptionLockTip.Pack(builder, _o.OptionLockTip));
		VectorOffset optionLockTypeListOffset = default;
		if (_o.OptionLockTypeList != null)
		{
			EOptionLockType[] data = _o.OptionLockTypeList.ToArray();
			optionLockTypeListOffset = CreateOptionLockTypeListVector(builder, data);
		}
		VectorOffset optionUnlockTypeListOffset = default;
		if (_o.OptionUnlockTypeList != null)
		{
			EOptionUnlockType[] data2 = _o.OptionUnlockTypeList.ToArray();
			optionUnlockTypeListOffset = CreateOptionUnlockTypeListVector(builder, data2);
		}
		Offset<ILongPressInteractConfig> longPressInteractConfigOffset = ((_o.LongPressInteractConfig == null) ? default(Offset<ILongPressInteractConfig>) : ILongPressInteractConfig.Pack(builder, _o.LongPressInteractConfig));
		return CreateIInteractOption(builder, guidOffset, type_type, typeOffset, _o.Icon, tidContentOffset, interactPointOffsetOffset, conditionOffset, confirmBoxOffset, _o.UniquenessTest, _o.DoIntactType, _o.Range, durationOffset, optionLockTipOffset, optionLockTypeListOffset, optionUnlockTypeListOffset, longPressInteractConfigOffset, _o.KeepInRecall, _o.NullMask);
	}
}
