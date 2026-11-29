using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILongPressInteractConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float PressDuration
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ILongPressEffectConfig? PressEffect
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ILongPressEffectConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TLongPressInteractStyleConfig StyleType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TLongPressInteractStyleConfig.NONE;
			}
			return (TLongPressInteractStyleConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool ResetFromCurrentProgress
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

	public ILongPressButtonActionMapping? LongPressButtonActionMapping
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ILongPressButtonActionMapping).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LongPressStartActionsLength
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

	public int LongPressInterruptedActionsLength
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

	public int LongPressSuccessActionsLength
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

	public int LongPressProgressActionsLength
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

	public static ILongPressInteractConfig GetRootAsILongPressInteractConfig(ByteBuffer _bb)
	{
		return GetRootAsILongPressInteractConfig(_bb, default);
	}

	public static ILongPressInteractConfig GetRootAsILongPressInteractConfig(ByteBuffer _bb, ILongPressInteractConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILongPressInteractConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Style<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILongPressInteractStyleConfigDefault StyleAsILongPressInteractStyleConfigDefault()
	{
		return this.Style<ILongPressInteractStyleConfigDefault>().Value;
	}

	public ILongPressInteractStyleConfigTimeBackInteract StyleAsILongPressInteractStyleConfigTimeBackInteract()
	{
		return this.Style<ILongPressInteractStyleConfigTimeBackInteract>().Value;
	}

	public ILongPressInteractStyleCoreFix StyleAsILongPressInteractStyleCoreFix()
	{
		return this.Style<ILongPressInteractStyleCoreFix>().Value;
	}

	public ILongPressInteractStyleSwordRider StyleAsILongPressInteractStyleSwordRider()
	{
		return this.Style<ILongPressInteractStyleSwordRider>().Value;
	}

	public IActionInfo? LongPressStartActions(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? LongPressInterruptedActions(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? LongPressSuccessActions(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ILongPressProgressAction? LongPressProgressActions(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(ILongPressProgressAction).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILongPressInteractConfig> CreateILongPressInteractConfig(FlatBufferBuilder builder, float PressDuration = 0f, Offset<ILongPressEffectConfig> PressEffectOffset = default(Offset<ILongPressEffectConfig>), TLongPressInteractStyleConfig Style_type = TLongPressInteractStyleConfig.NONE, int StyleOffset = 0, bool ResetFromCurrentProgress = false, Offset<ILongPressButtonActionMapping> LongPressButtonActionMappingOffset = default(Offset<ILongPressButtonActionMapping>), VectorOffset LongPressStartActionsOffset = default(VectorOffset), VectorOffset LongPressInterruptedActionsOffset = default(VectorOffset), VectorOffset LongPressSuccessActionsOffset = default(VectorOffset), VectorOffset LongPressProgressActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddLongPressProgressActions(builder, LongPressProgressActionsOffset);
		AddLongPressSuccessActions(builder, LongPressSuccessActionsOffset);
		AddLongPressInterruptedActions(builder, LongPressInterruptedActionsOffset);
		AddLongPressStartActions(builder, LongPressStartActionsOffset);
		AddLongPressButtonActionMapping(builder, LongPressButtonActionMappingOffset);
		AddStyle(builder, StyleOffset);
		AddPressEffect(builder, PressEffectOffset);
		AddPressDuration(builder, PressDuration);
		AddNullMask(builder, NullMask);
		AddResetFromCurrentProgress(builder, ResetFromCurrentProgress);
		AddStyleType(builder, Style_type);
		return EndILongPressInteractConfig(builder);
	}

	public static void StartILongPressInteractConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddPressDuration(FlatBufferBuilder builder, float pressDuration)
	{
		builder.AddFloat(0, pressDuration, 0.0);
	}

	public static void AddPressEffect(FlatBufferBuilder builder, Offset<ILongPressEffectConfig> pressEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pressEffectOffset.Value, 0);
	}

	public static void AddStyleType(FlatBufferBuilder builder, TLongPressInteractStyleConfig styleType)
	{
		builder.AddByte(2, (byte)styleType, (byte)0);
	}

	public static void AddStyle(FlatBufferBuilder builder, int styleOffset)
	{
		builder.AddOffset(3, styleOffset, 0);
	}

	public static void AddResetFromCurrentProgress(FlatBufferBuilder builder, bool resetFromCurrentProgress)
	{
		builder.AddBool(4, resetFromCurrentProgress, false);
	}

	public static void AddLongPressButtonActionMapping(FlatBufferBuilder builder, Offset<ILongPressButtonActionMapping> longPressButtonActionMappingOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, longPressButtonActionMappingOffset.Value, 0);
	}

	public static void AddLongPressStartActions(FlatBufferBuilder builder, VectorOffset longPressStartActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, longPressStartActionsOffset.Value, 0);
	}

	public static VectorOffset CreateLongPressStartActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLongPressStartActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLongPressStartActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLongPressStartActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLongPressStartActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLongPressInterruptedActions(FlatBufferBuilder builder, VectorOffset longPressInterruptedActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, longPressInterruptedActionsOffset.Value, 0);
	}

	public static VectorOffset CreateLongPressInterruptedActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLongPressInterruptedActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLongPressInterruptedActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLongPressInterruptedActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLongPressInterruptedActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLongPressSuccessActions(FlatBufferBuilder builder, VectorOffset longPressSuccessActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, longPressSuccessActionsOffset.Value, 0);
	}

	public static VectorOffset CreateLongPressSuccessActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLongPressSuccessActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLongPressSuccessActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLongPressSuccessActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLongPressSuccessActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLongPressProgressActions(FlatBufferBuilder builder, VectorOffset longPressProgressActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, longPressProgressActionsOffset.Value, 0);
	}

	public static VectorOffset CreateLongPressProgressActionsVector(FlatBufferBuilder builder, Offset<ILongPressProgressAction>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLongPressProgressActionsVectorBlock(FlatBufferBuilder builder, Offset<ILongPressProgressAction>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILongPressProgressAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLongPressProgressActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILongPressProgressAction>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILongPressProgressAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLongPressProgressActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILongPressProgressAction>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLongPressProgressActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(10, nullMask, (byte)0);
	}

	public static Offset<ILongPressInteractConfig> EndILongPressInteractConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILongPressInteractConfig>(builder.EndTable());
	}

	public ILongPressInteractConfigT UnPack()
	{
		ILongPressInteractConfigT longPressInteractConfigT = new ILongPressInteractConfigT();
		UnPackTo(longPressInteractConfigT);
		return longPressInteractConfigT;
	}

	public void UnPackTo(ILongPressInteractConfigT _o)
	{
		_o.PressDuration = PressDuration;
		_o.PressEffect = (PressEffect.HasValue ? PressEffect.Value.UnPack() : null);
		_o.Style = new TLongPressInteractStyleConfigUnion();
		_o.Style.Type = StyleType;
		switch (StyleType)
		{
		case TLongPressInteractStyleConfig.ILongPressInteractStyleConfigDefault:
			_o.Style.Value = (this.Style<ILongPressInteractStyleConfigDefault>().HasValue ? this.Style<ILongPressInteractStyleConfigDefault>().Value.UnPack() : null);
			break;
		case TLongPressInteractStyleConfig.ILongPressInteractStyleConfigTimeBackInteract:
			_o.Style.Value = (this.Style<ILongPressInteractStyleConfigTimeBackInteract>().HasValue ? this.Style<ILongPressInteractStyleConfigTimeBackInteract>().Value.UnPack() : null);
			break;
		case TLongPressInteractStyleConfig.ILongPressInteractStyleCoreFix:
			_o.Style.Value = (this.Style<ILongPressInteractStyleCoreFix>().HasValue ? this.Style<ILongPressInteractStyleCoreFix>().Value.UnPack() : null);
			break;
		case TLongPressInteractStyleConfig.ILongPressInteractStyleSwordRider:
			_o.Style.Value = (this.Style<ILongPressInteractStyleSwordRider>().HasValue ? this.Style<ILongPressInteractStyleSwordRider>().Value.UnPack() : null);
			break;
		}
		_o.ResetFromCurrentProgress = ResetFromCurrentProgress;
		_o.LongPressButtonActionMapping = (LongPressButtonActionMapping.HasValue ? LongPressButtonActionMapping.Value.UnPack() : null);
		_o.LongPressStartActions = new List<IActionInfoT>();
		for (int i = 0; i < LongPressStartActionsLength; i++)
		{
			_o.LongPressStartActions.Add(LongPressStartActions(i).HasValue ? LongPressStartActions(i).Value.UnPack() : null);
		}
		_o.LongPressInterruptedActions = new List<IActionInfoT>();
		for (int j = 0; j < LongPressInterruptedActionsLength; j++)
		{
			_o.LongPressInterruptedActions.Add(LongPressInterruptedActions(j).HasValue ? LongPressInterruptedActions(j).Value.UnPack() : null);
		}
		_o.LongPressSuccessActions = new List<IActionInfoT>();
		for (int k = 0; k < LongPressSuccessActionsLength; k++)
		{
			_o.LongPressSuccessActions.Add(LongPressSuccessActions(k).HasValue ? LongPressSuccessActions(k).Value.UnPack() : null);
		}
		_o.LongPressProgressActions = new List<ILongPressProgressActionT>();
		for (int l = 0; l < LongPressProgressActionsLength; l++)
		{
			_o.LongPressProgressActions.Add(LongPressProgressActions(l).HasValue ? LongPressProgressActions(l).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ILongPressInteractConfig> Pack(FlatBufferBuilder builder, ILongPressInteractConfigT _o)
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
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ILongPressEffectConfig> pressEffectOffset = ((_o.PressEffect == null) ? default(Offset<ILongPressEffectConfig>) : ILongPressEffectConfig.Pack(builder, _o.PressEffect));
		TLongPressInteractStyleConfig style_type = ((_o.Style != null) ? _o.Style.Type : TLongPressInteractStyleConfig.NONE);
		int styleOffset = ((_o.Style != null) ? TLongPressInteractStyleConfigUnion.Pack(builder, _o.Style) : 0);
		Offset<ILongPressButtonActionMapping> longPressButtonActionMappingOffset = ((_o.LongPressButtonActionMapping == null) ? default(Offset<ILongPressButtonActionMapping>) : ILongPressButtonActionMapping.Pack(builder, _o.LongPressButtonActionMapping));
		VectorOffset longPressStartActionsOffset = default;
		if (_o.LongPressStartActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.LongPressStartActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.LongPressStartActions[i]);
			}
			longPressStartActionsOffset = CreateLongPressStartActionsVector(builder, array);
		}
		VectorOffset longPressInterruptedActionsOffset = default;
		if (_o.LongPressInterruptedActions != null)
		{
			Offset<IActionInfo>[] array2 = new Offset<IActionInfo>[_o.LongPressInterruptedActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IActionInfo.Pack(builder, _o.LongPressInterruptedActions[j]);
			}
			longPressInterruptedActionsOffset = CreateLongPressInterruptedActionsVector(builder, array2);
		}
		VectorOffset longPressSuccessActionsOffset = default;
		if (_o.LongPressSuccessActions != null)
		{
			Offset<IActionInfo>[] array3 = new Offset<IActionInfo>[_o.LongPressSuccessActions.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IActionInfo.Pack(builder, _o.LongPressSuccessActions[k]);
			}
			longPressSuccessActionsOffset = CreateLongPressSuccessActionsVector(builder, array3);
		}
		VectorOffset longPressProgressActionsOffset = default;
		if (_o.LongPressProgressActions != null)
		{
			Offset<ILongPressProgressAction>[] array4 = new Offset<ILongPressProgressAction>[_o.LongPressProgressActions.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = ILongPressProgressAction.Pack(builder, _o.LongPressProgressActions[l]);
			}
			longPressProgressActionsOffset = CreateLongPressProgressActionsVector(builder, array4);
		}
		return CreateILongPressInteractConfig(builder, _o.PressDuration, pressEffectOffset, style_type, styleOffset, _o.ResetFromCurrentProgress, longPressButtonActionMappingOffset, longPressStartActionsOffset, longPressInterruptedActionsOffset, longPressSuccessActionsOffset, longPressProgressActionsOffset, _o.NullMask);
	}
}
