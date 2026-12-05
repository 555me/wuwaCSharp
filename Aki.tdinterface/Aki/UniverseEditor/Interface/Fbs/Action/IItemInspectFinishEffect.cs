using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IItemInspectFinishEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EffectListTypeLength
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

	public int EffectListLength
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

	public float ProtectTime
	{
		get
		{
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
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

	public static IItemInspectFinishEffect GetRootAsIItemInspectFinishEffect(ByteBuffer _bb)
	{
		return GetRootAsIItemInspectFinishEffect(_bb, default);
	}

	public static IItemInspectFinishEffect GetRootAsIItemInspectFinishEffect(ByteBuffer _bb, IItemInspectFinishEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IItemInspectFinishEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TInteractEffect EffectListType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TInteractEffect.NONE;
		}
		return (TInteractEffect)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TInteractEffect> GetEffectListTypeBytes()
	{
		return __p.__vector_as_span<TInteractEffect>(4, 1);
	}

	public TInteractEffect[] GetEffectListTypeArray()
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

	public TTable? EffectList<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IItemInspectFinishEffect> CreateIItemInspectFinishEffect(FlatBufferBuilder builder, VectorOffset EffectList_typeOffset = default(VectorOffset), VectorOffset EffectListOffset = default(VectorOffset), float ProtectTime = 0f, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddProtectTime(builder, ProtectTime);
		AddEffectList(builder, EffectListOffset);
		AddEffectListType(builder, EffectList_typeOffset);
		AddNullMask(builder, NullMask);
		return EndIItemInspectFinishEffect(builder);
	}

	public static void StartIItemInspectFinishEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddEffectListType(FlatBufferBuilder builder, VectorOffset effectListTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, effectListTypeOffset.Value, 0);
	}

	public static VectorOffset CreateEffectListTypeVector(FlatBufferBuilder builder, TInteractEffect[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectListTypeVectorBlock(FlatBufferBuilder builder, TInteractEffect[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TInteractEffect>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectListTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TInteractEffect> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TInteractEffect>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectListTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TInteractEffect>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEffectListTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddEffectList(FlatBufferBuilder builder, VectorOffset effectListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectListOffset.Value, 0);
	}

	public static VectorOffset CreateEffectListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEffectListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddProtectTime(FlatBufferBuilder builder, float protectTime)
	{
		builder.AddFloat(2, protectTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IItemInspectFinishEffect> EndIItemInspectFinishEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IItemInspectFinishEffect>(builder.EndTable());
	}

	public IItemInspectFinishEffectT UnPack()
	{
		IItemInspectFinishEffectT itemInspectFinishEffectT = new IItemInspectFinishEffectT();
		UnPackTo(itemInspectFinishEffectT);
		return itemInspectFinishEffectT;
	}

	public void UnPackTo(IItemInspectFinishEffectT _o)
	{
		_o.EffectList = new List<TInteractEffectUnion>();
		for (int i = 0; i < EffectListLength; i++)
		{
			TInteractEffectUnion tInteractEffectUnion = new TInteractEffectUnion();
			tInteractEffectUnion.Type = EffectListType(i);
			switch (EffectListType(i))
			{
			case TInteractEffect.IExecuteTag:
				tInteractEffectUnion.Value = (this.EffectList<IExecuteTag>(i).HasValue ? this.EffectList<IExecuteTag>(i).Value.UnPack() : null);
				break;
			case TInteractEffect.IModifyTipText:
				tInteractEffectUnion.Value = (this.EffectList<IModifyTipText>(i).HasValue ? this.EffectList<IModifyTipText>(i).Value.UnPack() : null);
				break;
			case TInteractEffect.ITriggerDialogues:
				tInteractEffectUnion.Value = (this.EffectList<ITriggerDialogues>(i).HasValue ? this.EffectList<ITriggerDialogues>(i).Value.UnPack() : null);
				break;
			case TInteractEffect.ITriggerVoiceDialogues:
				tInteractEffectUnion.Value = (this.EffectList<ITriggerVoiceDialogues>(i).HasValue ? this.EffectList<ITriggerVoiceDialogues>(i).Value.UnPack() : null);
				break;
			}
			_o.EffectList.Add(tInteractEffectUnion);
		}
		_o.ProtectTime = ProtectTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IItemInspectFinishEffect> Pack(FlatBufferBuilder builder, IItemInspectFinishEffectT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset effectList_typeOffset = default;
		if (_o.EffectList != null)
		{
			TInteractEffect[] array = new TInteractEffect[_o.EffectList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.EffectList[i].Type;
			}
			effectList_typeOffset = CreateEffectListTypeVector(builder, array);
		}
		VectorOffset effectListOffset = default;
		if (_o.EffectList != null)
		{
			int[] array2 = new int[_o.EffectList.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TInteractEffectUnion.Pack(builder, _o.EffectList[j]);
			}
			effectListOffset = CreateEffectListVector(builder, array2);
		}
		return CreateIItemInspectFinishEffect(builder, effectList_typeOffset, effectListOffset, _o.ProtectTime, _o.NullMask);
	}
}
