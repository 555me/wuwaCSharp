using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInteractPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Tag
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InteractEffectsTypeLength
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

	public int InteractEffectsLength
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

	public bool IsValidPoint
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float ProtectTime
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool CancelRaycast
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

	public IDragInteractPointInteraction? InteractionConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IDragInteractPointInteraction).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IInteractPoint GetRootAsIInteractPoint(ByteBuffer _bb)
	{
		return GetRootAsIInteractPoint(_bb, default);
	}

	public static IInteractPoint GetRootAsIInteractPoint(ByteBuffer _bb, IInteractPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TInteractEffect InteractEffectsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return TInteractEffect.NONE;
		}
		return (TInteractEffect)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TInteractEffect> GetInteractEffectsTypeBytes()
	{
		return __p.__vector_as_span<TInteractEffect>(6, 1);
	}

	public TInteractEffect[] GetInteractEffectsTypeArray()
	{
		int num = __p.__offset(6);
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

	public TTable? InteractEffects<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IInteractPoint> CreateIInteractPoint(FlatBufferBuilder builder, int Tag = 0, VectorOffset InteractEffects_typeOffset = default(VectorOffset), VectorOffset InteractEffectsOffset = default(VectorOffset), bool IsValidPoint = false, float ProtectTime = 0f, bool CancelRaycast = false, Offset<IDragInteractPointInteraction> InteractionConfigOffset = default(Offset<IDragInteractPointInteraction>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddInteractionConfig(builder, InteractionConfigOffset);
		AddProtectTime(builder, ProtectTime);
		AddInteractEffects(builder, InteractEffectsOffset);
		AddInteractEffectsType(builder, InteractEffects_typeOffset);
		AddTag(builder, Tag);
		AddNullMask(builder, NullMask);
		AddCancelRaycast(builder, CancelRaycast);
		AddIsValidPoint(builder, IsValidPoint);
		return EndIInteractPoint(builder);
	}

	public static void StartIInteractPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddTag(FlatBufferBuilder builder, int tag)
	{
		builder.AddInt(0, tag, 0);
	}

	public static void AddInteractEffectsType(FlatBufferBuilder builder, VectorOffset interactEffectsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, interactEffectsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateInteractEffectsTypeVector(FlatBufferBuilder builder, TInteractEffect[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractEffectsTypeVectorBlock(FlatBufferBuilder builder, TInteractEffect[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TInteractEffect>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractEffectsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TInteractEffect> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TInteractEffect>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractEffectsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TInteractEffect>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInteractEffectsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddInteractEffects(FlatBufferBuilder builder, VectorOffset interactEffectsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, interactEffectsOffset.Value, 0);
	}

	public static VectorOffset CreateInteractEffectsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractEffectsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractEffectsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractEffectsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInteractEffectsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsValidPoint(FlatBufferBuilder builder, bool isValidPoint)
	{
		builder.AddBool(3, isValidPoint, false);
	}

	public static void AddProtectTime(FlatBufferBuilder builder, float protectTime)
	{
		builder.AddFloat(4, protectTime, 0.0);
	}

	public static void AddCancelRaycast(FlatBufferBuilder builder, bool cancelRaycast)
	{
		builder.AddBool(5, cancelRaycast, false);
	}

	public static void AddInteractionConfig(FlatBufferBuilder builder, Offset<IDragInteractPointInteraction> interactionConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, interactionConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IInteractPoint> EndIInteractPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractPoint>(builder.EndTable());
	}

	public IInteractPointT UnPack()
	{
		IInteractPointT interactPointT = new IInteractPointT();
		UnPackTo(interactPointT);
		return interactPointT;
	}

	public void UnPackTo(IInteractPointT _o)
	{
		_o.Tag = Tag;
		_o.InteractEffects = new List<TInteractEffectUnion>();
		for (int i = 0; i < InteractEffectsLength; i++)
		{
			TInteractEffectUnion tInteractEffectUnion = new TInteractEffectUnion();
			tInteractEffectUnion.Type = InteractEffectsType(i);
			switch (InteractEffectsType(i))
			{
			case TInteractEffect.IExecuteTag:
				tInteractEffectUnion.Value = (this.InteractEffects<IExecuteTag>(i).HasValue ? this.InteractEffects<IExecuteTag>(i).Value.UnPack() : null);
				break;
			case TInteractEffect.IModifyTipText:
				tInteractEffectUnion.Value = (this.InteractEffects<IModifyTipText>(i).HasValue ? this.InteractEffects<IModifyTipText>(i).Value.UnPack() : null);
				break;
			case TInteractEffect.ITriggerDialogues:
				tInteractEffectUnion.Value = (this.InteractEffects<ITriggerDialogues>(i).HasValue ? this.InteractEffects<ITriggerDialogues>(i).Value.UnPack() : null);
				break;
			case TInteractEffect.ITriggerVoiceDialogues:
				tInteractEffectUnion.Value = (this.InteractEffects<ITriggerVoiceDialogues>(i).HasValue ? this.InteractEffects<ITriggerVoiceDialogues>(i).Value.UnPack() : null);
				break;
			}
			_o.InteractEffects.Add(tInteractEffectUnion);
		}
		_o.IsValidPoint = IsValidPoint;
		_o.ProtectTime = ProtectTime;
		_o.CancelRaycast = CancelRaycast;
		_o.InteractionConfig = (InteractionConfig.HasValue ? InteractionConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IInteractPoint> Pack(FlatBufferBuilder builder, IInteractPointT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset interactEffects_typeOffset = default;
		if (_o.InteractEffects != null)
		{
			TInteractEffect[] array = new TInteractEffect[_o.InteractEffects.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.InteractEffects[i].Type;
			}
			interactEffects_typeOffset = CreateInteractEffectsTypeVector(builder, array);
		}
		VectorOffset interactEffectsOffset = default;
		if (_o.InteractEffects != null)
		{
			int[] array2 = new int[_o.InteractEffects.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TInteractEffectUnion.Pack(builder, _o.InteractEffects[j]);
			}
			interactEffectsOffset = CreateInteractEffectsVector(builder, array2);
		}
		Offset<IDragInteractPointInteraction> interactionConfigOffset = ((_o.InteractionConfig == null) ? default(Offset<IDragInteractPointInteraction>) : IDragInteractPointInteraction.Pack(builder, _o.InteractionConfig));
		return CreateIInteractPoint(builder, _o.Tag, interactEffects_typeOffset, interactEffectsOffset, _o.IsValidPoint, _o.ProtectTime, _o.CancelRaycast, interactionConfigOffset, _o.NullMask);
	}
}
