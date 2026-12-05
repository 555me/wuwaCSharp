using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISequenceInteractStage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EnterStageEffectsTypeLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EnterStageEffectsLength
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

	public int InteractPointsLength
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

	public string UiTipText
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

	public bool IsResetAfterStageEnd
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

	public static ISequenceInteractStage GetRootAsISequenceInteractStage(ByteBuffer _bb)
	{
		return GetRootAsISequenceInteractStage(_bb, default);
	}

	public static ISequenceInteractStage GetRootAsISequenceInteractStage(ByteBuffer _bb, ISequenceInteractStage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISequenceInteractStage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TInteractEffect EnterStageEffectsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TInteractEffect.NONE;
		}
		return (TInteractEffect)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TInteractEffect> GetEnterStageEffectsTypeBytes()
	{
		return __p.__vector_as_span<TInteractEffect>(4, 1);
	}

	public TInteractEffect[] GetEnterStageEffectsTypeArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TInteractEffect[] array = new TInteractEffect[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TInteractEffect)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? EnterStageEffects<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public IInteractPoint? InteractPoints(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IInteractPoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetUiTipTextBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetUiTipTextArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<ISequenceInteractStage> CreateISequenceInteractStage(FlatBufferBuilder builder, VectorOffset EnterStageEffects_typeOffset = default(VectorOffset), VectorOffset EnterStageEffectsOffset = default(VectorOffset), VectorOffset InteractPointsOffset = default(VectorOffset), StringOffset UiTipTextOffset = default(StringOffset), bool IsResetAfterStageEnd = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddUiTipText(builder, UiTipTextOffset);
		AddInteractPoints(builder, InteractPointsOffset);
		AddEnterStageEffects(builder, EnterStageEffectsOffset);
		AddEnterStageEffectsType(builder, EnterStageEffects_typeOffset);
		AddNullMask(builder, NullMask);
		AddIsResetAfterStageEnd(builder, IsResetAfterStageEnd);
		return EndISequenceInteractStage(builder);
	}

	public static void StartISequenceInteractStage(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddEnterStageEffectsType(FlatBufferBuilder builder, VectorOffset enterStageEffectsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, enterStageEffectsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateEnterStageEffectsTypeVector(FlatBufferBuilder builder, TInteractEffect[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterStageEffectsTypeVectorBlock(FlatBufferBuilder builder, TInteractEffect[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TInteractEffect>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterStageEffectsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TInteractEffect> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TInteractEffect>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterStageEffectsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TInteractEffect>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEnterStageEffectsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddEnterStageEffects(FlatBufferBuilder builder, VectorOffset enterStageEffectsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, enterStageEffectsOffset.Value, 0);
	}

	public static VectorOffset CreateEnterStageEffectsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterStageEffectsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterStageEffectsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterStageEffectsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEnterStageEffectsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddInteractPoints(FlatBufferBuilder builder, VectorOffset interactPointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, interactPointsOffset.Value, 0);
	}

	public static VectorOffset CreateInteractPointsVector(FlatBufferBuilder builder, Offset<IInteractPoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractPointsVectorBlock(FlatBufferBuilder builder, Offset<IInteractPoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IInteractPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractPointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IInteractPoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IInteractPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractPointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IInteractPoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInteractPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddUiTipText(FlatBufferBuilder builder, StringOffset uiTipTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, uiTipTextOffset.Value, 0);
	}

	public static void AddIsResetAfterStageEnd(FlatBufferBuilder builder, bool isResetAfterStageEnd)
	{
		builder.AddBool(4, isResetAfterStageEnd, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ISequenceInteractStage> EndISequenceInteractStage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISequenceInteractStage>(builder.EndTable());
	}

	public ISequenceInteractStageT UnPack()
	{
		ISequenceInteractStageT sequenceInteractStageT = new ISequenceInteractStageT();
		UnPackTo(sequenceInteractStageT);
		return sequenceInteractStageT;
	}

	public void UnPackTo(ISequenceInteractStageT _o)
	{
		_o.EnterStageEffects = new List<TInteractEffectUnion>();
		for (int i = 0; i < EnterStageEffectsLength; i++)
		{
			TInteractEffectUnion tInteractEffectUnion = new TInteractEffectUnion();
			tInteractEffectUnion.Type = EnterStageEffectsType(i);
			switch (EnterStageEffectsType(i))
			{
			case TInteractEffect.IExecuteTag:
				tInteractEffectUnion.Value = (this.EnterStageEffects<IExecuteTag>(i).HasValue ? this.EnterStageEffects<IExecuteTag>(i).Value.UnPack() : null);
				break;
			case TInteractEffect.IModifyTipText:
				tInteractEffectUnion.Value = (this.EnterStageEffects<IModifyTipText>(i).HasValue ? this.EnterStageEffects<IModifyTipText>(i).Value.UnPack() : null);
				break;
			case TInteractEffect.ITriggerDialogues:
				tInteractEffectUnion.Value = (this.EnterStageEffects<ITriggerDialogues>(i).HasValue ? this.EnterStageEffects<ITriggerDialogues>(i).Value.UnPack() : null);
				break;
			case TInteractEffect.ITriggerVoiceDialogues:
				tInteractEffectUnion.Value = (this.EnterStageEffects<ITriggerVoiceDialogues>(i).HasValue ? this.EnterStageEffects<ITriggerVoiceDialogues>(i).Value.UnPack() : null);
				break;
			}
			_o.EnterStageEffects.Add(tInteractEffectUnion);
		}
		_o.InteractPoints = new List<IInteractPointT>();
		for (int j = 0; j < InteractPointsLength; j++)
		{
			_o.InteractPoints.Add(InteractPoints(j).HasValue ? InteractPoints(j).Value.UnPack() : null);
		}
		_o.UiTipText = UiTipText;
		_o.IsResetAfterStageEnd = IsResetAfterStageEnd;
		_o.NullMask = NullMask;
	}

	public static Offset<ISequenceInteractStage> Pack(FlatBufferBuilder builder, ISequenceInteractStageT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset enterStageEffects_typeOffset = default;
		if (_o.EnterStageEffects != null)
		{
			TInteractEffect[] array = new TInteractEffect[_o.EnterStageEffects.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.EnterStageEffects[i].Type;
			}
			enterStageEffects_typeOffset = CreateEnterStageEffectsTypeVector(builder, array);
		}
		VectorOffset enterStageEffectsOffset = default;
		if (_o.EnterStageEffects != null)
		{
			int[] array2 = new int[_o.EnterStageEffects.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TInteractEffectUnion.Pack(builder, _o.EnterStageEffects[j]);
			}
			enterStageEffectsOffset = CreateEnterStageEffectsVector(builder, array2);
		}
		VectorOffset interactPointsOffset = default;
		if (_o.InteractPoints != null)
		{
			Offset<IInteractPoint>[] array3 = new Offset<IInteractPoint>[_o.InteractPoints.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IInteractPoint.Pack(builder, _o.InteractPoints[k]);
			}
			interactPointsOffset = CreateInteractPointsVector(builder, array3);
		}
		StringOffset uiTipTextOffset = ((_o.UiTipText == null) ? default(StringOffset) : builder.CreateString(_o.UiTipText));
		return CreateISequenceInteractStage(builder, enterStageEffects_typeOffset, enterStageEffectsOffset, interactPointsOffset, uiTipTextOffset, _o.IsResetAfterStageEnd, _o.NullMask);
	}
}
