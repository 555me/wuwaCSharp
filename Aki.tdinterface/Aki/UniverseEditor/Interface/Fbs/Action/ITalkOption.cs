using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidTalkOption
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

	public int TextId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PlotLineId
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

	public string PlotLineKey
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

	public int Icon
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

	public IChangeIcon? ChangeIcon
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IChangeIcon).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool ReadMarkEnabled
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

	public int ActionsLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ETalkOptionStyle OptionStyle
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return ETalkOptionStyle.Default;
			}
			return (ETalkOptionStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTalkOptionPreCondition PreConditionType
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return TTalkOptionPreCondition.NONE;
			}
			return (TTalkOptionPreCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool _Folded
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EEditFlag _EditFlag
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return EEditFlag.Add;
			}
			return (EEditFlag)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IOptionLockTip? OptionLockTip
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return default(IOptionLockTip).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TTalkOptionParam TypeParamsType
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return TTalkOptionParam.NONE;
			}
			return (TTalkOptionParam)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool HiddenOption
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

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITalkOption GetRootAsITalkOption(ByteBuffer _bb)
	{
		return GetRootAsITalkOption(_bb, default);
	}

	public static ITalkOption GetRootAsITalkOption(ByteBuffer _bb, ITalkOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidTalkOptionBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTidTalkOptionArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetPlotLineKeyBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetPlotLineKeyArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public IActionInfo? Actions(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? PreCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITalkOptionCondition PreConditionAsITalkOptionCondition()
	{
		return this.PreCondition<ITalkOptionCondition>().Value;
	}

	public ITalkOptionFirstSelect PreConditionAsITalkOptionFirstSelect()
	{
		return this.PreCondition<ITalkOptionFirstSelect>().Value;
	}

	public ITalkOptionPreOption PreConditionAsITalkOptionPreOption()
	{
		return this.PreCondition<ITalkOptionPreOption>().Value;
	}

	public ITalkOptionSystemCondition PreConditionAsITalkOptionSystemCondition()
	{
		return this.PreCondition<ITalkOptionSystemCondition>().Value;
	}

	public TTable? TypeParams<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITalkOptionPhoneMessageEmoji TypeParamsAsITalkOptionPhoneMessageEmoji()
	{
		return this.TypeParams<ITalkOptionPhoneMessageEmoji>().Value;
	}

	public ITalkOptionQteFailed TypeParamsAsITalkOptionQteFailed()
	{
		return this.TypeParams<ITalkOptionQteFailed>().Value;
	}

	public ITalkOptionQteFailedDelayExec TypeParamsAsITalkOptionQteFailedDelayExec()
	{
		return this.TypeParams<ITalkOptionQteFailedDelayExec>().Value;
	}

	public ITalkOptionQteSucceed TypeParamsAsITalkOptionQteSucceed()
	{
		return this.TypeParams<ITalkOptionQteSucceed>().Value;
	}

	public ITalkOptionQteSucceedDelayExec TypeParamsAsITalkOptionQteSucceedDelayExec()
	{
		return this.TypeParams<ITalkOptionQteSucceedDelayExec>().Value;
	}

	public ITalkOptionRogueRandomEvent TypeParamsAsITalkOptionRogueRandomEvent()
	{
		return this.TypeParams<ITalkOptionRogueRandomEvent>().Value;
	}

	public ITalkOptionVisualNovel TypeParamsAsITalkOptionVisualNovel()
	{
		return this.TypeParams<ITalkOptionVisualNovel>().Value;
	}

	public static Offset<ITalkOption> CreateITalkOption(FlatBufferBuilder builder, StringOffset TidTalkOptionOffset = default(StringOffset), int TextId = 0, int PlotLineId = 0, StringOffset PlotLineKeyOffset = default(StringOffset), int Icon = 0, Offset<IChangeIcon> ChangeIconOffset = default(Offset<IChangeIcon>), bool ReadMarkEnabled = false, VectorOffset ActionsOffset = default(VectorOffset), ETalkOptionStyle OptionStyle = ETalkOptionStyle.Default, TTalkOptionPreCondition PreCondition_type = TTalkOptionPreCondition.NONE, int PreConditionOffset = 0, bool _folded = false, EEditFlag _editFlag = EEditFlag.Add, Offset<IOptionLockTip> OptionLockTipOffset = default(Offset<IOptionLockTip>), TTalkOptionParam TypeParams_type = TTalkOptionParam.NONE, int TypeParamsOffset = 0, bool HiddenOption = false, ushort NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(18);
		AddTypeParams(builder, TypeParamsOffset);
		AddOptionLockTip(builder, OptionLockTipOffset);
		AddPreCondition(builder, PreConditionOffset);
		AddActions(builder, ActionsOffset);
		AddChangeIcon(builder, ChangeIconOffset);
		AddIcon(builder, Icon);
		AddPlotLineKey(builder, PlotLineKeyOffset);
		AddPlotLineId(builder, PlotLineId);
		AddTextId(builder, TextId);
		AddTidTalkOption(builder, TidTalkOptionOffset);
		AddNullMask(builder, NullMask);
		AddHiddenOption(builder, HiddenOption);
		AddTypeParamsType(builder, TypeParams_type);
		Add_EditFlag(builder, _editFlag);
		Add_Folded(builder, _folded);
		AddPreConditionType(builder, PreCondition_type);
		AddOptionStyle(builder, OptionStyle);
		AddReadMarkEnabled(builder, ReadMarkEnabled);
		return EndITalkOption(builder);
	}

	public static void StartITalkOption(FlatBufferBuilder builder)
	{
		builder.StartTable(18);
	}

	public static void AddTidTalkOption(FlatBufferBuilder builder, StringOffset tidTalkOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tidTalkOptionOffset.Value, 0);
	}

	public static void AddTextId(FlatBufferBuilder builder, int textId)
	{
		builder.AddInt(1, textId, 0);
	}

	public static void AddPlotLineId(FlatBufferBuilder builder, int plotLineId)
	{
		builder.AddInt(2, plotLineId, 0);
	}

	public static void AddPlotLineKey(FlatBufferBuilder builder, StringOffset plotLineKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, plotLineKeyOffset.Value, 0);
	}

	public static void AddIcon(FlatBufferBuilder builder, int icon)
	{
		builder.AddInt(4, icon, 0);
	}

	public static void AddChangeIcon(FlatBufferBuilder builder, Offset<IChangeIcon> changeIconOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, changeIconOffset.Value, 0);
	}

	public static void AddReadMarkEnabled(FlatBufferBuilder builder, bool readMarkEnabled)
	{
		builder.AddBool(6, readMarkEnabled, false);
	}

	public static void AddActions(FlatBufferBuilder builder, VectorOffset actionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, actionsOffset.Value, 0);
	}

	public static VectorOffset CreateActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOptionStyle(FlatBufferBuilder builder, ETalkOptionStyle optionStyle)
	{
		builder.AddByte(8, (byte)optionStyle, (byte)0);
	}

	public static void AddPreConditionType(FlatBufferBuilder builder, TTalkOptionPreCondition preConditionType)
	{
		builder.AddByte(9, (byte)preConditionType, (byte)0);
	}

	public static void AddPreCondition(FlatBufferBuilder builder, int preConditionOffset)
	{
		builder.AddOffset(10, preConditionOffset, 0);
	}

	public static void Add_Folded(FlatBufferBuilder builder, bool _Folded)
	{
		builder.AddBool(11, _Folded, false);
	}

	public static void Add_EditFlag(FlatBufferBuilder builder, EEditFlag _EditFlag)
	{
		builder.AddByte(12, (byte)_EditFlag, (byte)0);
	}

	public static void AddOptionLockTip(FlatBufferBuilder builder, Offset<IOptionLockTip> optionLockTipOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, optionLockTipOffset.Value, 0);
	}

	public static void AddTypeParamsType(FlatBufferBuilder builder, TTalkOptionParam typeParamsType)
	{
		builder.AddByte(14, (byte)typeParamsType, (byte)0);
	}

	public static void AddTypeParams(FlatBufferBuilder builder, int typeParamsOffset)
	{
		builder.AddOffset(15, typeParamsOffset, 0);
	}

	public static void AddHiddenOption(FlatBufferBuilder builder, bool hiddenOption)
	{
		builder.AddBool(16, hiddenOption, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(17, nullMask, (ushort)0);
	}

	public static Offset<ITalkOption> EndITalkOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkOption>(builder.EndTable());
	}

	public ITalkOptionT UnPack()
	{
		ITalkOptionT talkOptionT = new ITalkOptionT();
		UnPackTo(talkOptionT);
		return talkOptionT;
	}

	public void UnPackTo(ITalkOptionT _o)
	{
		_o.TidTalkOption = TidTalkOption;
		_o.TextId = TextId;
		_o.PlotLineId = PlotLineId;
		_o.PlotLineKey = PlotLineKey;
		_o.Icon = Icon;
		_o.ChangeIcon = (ChangeIcon.HasValue ? ChangeIcon.Value.UnPack() : null);
		_o.ReadMarkEnabled = ReadMarkEnabled;
		_o.Actions = new List<IActionInfoT>();
		for (int i = 0; i < ActionsLength; i++)
		{
			_o.Actions.Add(Actions(i).HasValue ? Actions(i).Value.UnPack() : null);
		}
		_o.OptionStyle = OptionStyle;
		_o.PreCondition = new TTalkOptionPreConditionUnion();
		_o.PreCondition.Type = PreConditionType;
		switch (PreConditionType)
		{
		case TTalkOptionPreCondition.ITalkOptionCondition:
			_o.PreCondition.Value = (this.PreCondition<ITalkOptionCondition>().HasValue ? this.PreCondition<ITalkOptionCondition>().Value.UnPack() : null);
			break;
		case TTalkOptionPreCondition.ITalkOptionFirstSelect:
			_o.PreCondition.Value = (this.PreCondition<ITalkOptionFirstSelect>().HasValue ? this.PreCondition<ITalkOptionFirstSelect>().Value.UnPack() : null);
			break;
		case TTalkOptionPreCondition.ITalkOptionPreOption:
			_o.PreCondition.Value = (this.PreCondition<ITalkOptionPreOption>().HasValue ? this.PreCondition<ITalkOptionPreOption>().Value.UnPack() : null);
			break;
		case TTalkOptionPreCondition.ITalkOptionSystemCondition:
			_o.PreCondition.Value = (this.PreCondition<ITalkOptionSystemCondition>().HasValue ? this.PreCondition<ITalkOptionSystemCondition>().Value.UnPack() : null);
			break;
		}
		_o._Folded = _Folded;
		_o._EditFlag = _EditFlag;
		_o.OptionLockTip = (OptionLockTip.HasValue ? OptionLockTip.Value.UnPack() : null);
		_o.TypeParams = new TTalkOptionParamUnion();
		_o.TypeParams.Type = TypeParamsType;
		switch (TypeParamsType)
		{
		case TTalkOptionParam.ITalkOptionPhoneMessageEmoji:
			_o.TypeParams.Value = (this.TypeParams<ITalkOptionPhoneMessageEmoji>().HasValue ? this.TypeParams<ITalkOptionPhoneMessageEmoji>().Value.UnPack() : null);
			break;
		case TTalkOptionParam.ITalkOptionQteFailed:
			_o.TypeParams.Value = (this.TypeParams<ITalkOptionQteFailed>().HasValue ? this.TypeParams<ITalkOptionQteFailed>().Value.UnPack() : null);
			break;
		case TTalkOptionParam.ITalkOptionQteFailedDelayExec:
			_o.TypeParams.Value = (this.TypeParams<ITalkOptionQteFailedDelayExec>().HasValue ? this.TypeParams<ITalkOptionQteFailedDelayExec>().Value.UnPack() : null);
			break;
		case TTalkOptionParam.ITalkOptionQteSucceed:
			_o.TypeParams.Value = (this.TypeParams<ITalkOptionQteSucceed>().HasValue ? this.TypeParams<ITalkOptionQteSucceed>().Value.UnPack() : null);
			break;
		case TTalkOptionParam.ITalkOptionQteSucceedDelayExec:
			_o.TypeParams.Value = (this.TypeParams<ITalkOptionQteSucceedDelayExec>().HasValue ? this.TypeParams<ITalkOptionQteSucceedDelayExec>().Value.UnPack() : null);
			break;
		case TTalkOptionParam.ITalkOptionRogueRandomEvent:
			_o.TypeParams.Value = (this.TypeParams<ITalkOptionRogueRandomEvent>().HasValue ? this.TypeParams<ITalkOptionRogueRandomEvent>().Value.UnPack() : null);
			break;
		case TTalkOptionParam.ITalkOptionVisualNovel:
			_o.TypeParams.Value = (this.TypeParams<ITalkOptionVisualNovel>().HasValue ? this.TypeParams<ITalkOptionVisualNovel>().Value.UnPack() : null);
			break;
		}
		_o.HiddenOption = HiddenOption;
		_o.NullMask = NullMask;
	}

	public static Offset<ITalkOption> Pack(FlatBufferBuilder builder, ITalkOptionT _o)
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
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidTalkOptionOffset = ((_o.TidTalkOption == null) ? default(StringOffset) : builder.CreateString(_o.TidTalkOption));
		StringOffset plotLineKeyOffset = ((_o.PlotLineKey == null) ? default(StringOffset) : builder.CreateString(_o.PlotLineKey));
		Offset<IChangeIcon> changeIconOffset = ((_o.ChangeIcon == null) ? default(Offset<IChangeIcon>) : IChangeIcon.Pack(builder, _o.ChangeIcon));
		VectorOffset actionsOffset = default;
		if (_o.Actions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.Actions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.Actions[i]);
			}
			actionsOffset = CreateActionsVector(builder, array);
		}
		TTalkOptionPreCondition preCondition_type = ((_o.PreCondition != null) ? _o.PreCondition.Type : TTalkOptionPreCondition.NONE);
		int preConditionOffset = ((_o.PreCondition != null) ? TTalkOptionPreConditionUnion.Pack(builder, _o.PreCondition) : 0);
		Offset<IOptionLockTip> optionLockTipOffset = ((_o.OptionLockTip == null) ? default(Offset<IOptionLockTip>) : IOptionLockTip.Pack(builder, _o.OptionLockTip));
		TTalkOptionParam typeParams_type = ((_o.TypeParams != null) ? _o.TypeParams.Type : TTalkOptionParam.NONE);
		int typeParamsOffset = ((_o.TypeParams != null) ? TTalkOptionParamUnion.Pack(builder, _o.TypeParams) : 0);
		return CreateITalkOption(builder, tidTalkOptionOffset, _o.TextId, _o.PlotLineId, plotLineKeyOffset, _o.Icon, changeIconOffset, _o.ReadMarkEnabled, actionsOffset, _o.OptionStyle, preCondition_type, preConditionOffset, _o._Folded, _o._EditFlag, optionLockTipOffset, typeParams_type, typeParamsOffset, _o.HiddenOption, _o.NullMask);
	}
}
