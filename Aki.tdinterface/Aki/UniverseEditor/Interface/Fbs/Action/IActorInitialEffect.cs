using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorInitialEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EffectIdsLength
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

	public int EffectIdsMaleVariantLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IActorInitialEffect GetRootAsIActorInitialEffect(ByteBuffer _bb)
	{
		return GetRootAsIActorInitialEffect(_bb, default);
	}

	public static IActorInitialEffect GetRootAsIActorInitialEffect(ByteBuffer _bb, IActorInitialEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorInitialEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EffectIds(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEffectIdsBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetEffectIdsArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public int EffectIdsMaleVariant(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEffectIdsMaleVariantBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetEffectIdsMaleVariantArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IActorInitialEffect> CreateIActorInitialEffect(FlatBufferBuilder builder, VectorOffset EffectIdsOffset = default(VectorOffset), VectorOffset EffectIdsMaleVariantOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEffectIdsMaleVariant(builder, EffectIdsMaleVariantOffset);
		AddEffectIds(builder, EffectIdsOffset);
		AddNullMask(builder, NullMask);
		return EndIActorInitialEffect(builder);
	}

	public static void StartIActorInitialEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEffectIds(FlatBufferBuilder builder, VectorOffset effectIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, effectIdsOffset.Value, 0);
	}

	public static VectorOffset CreateEffectIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEffectIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEffectIdsMaleVariant(FlatBufferBuilder builder, VectorOffset effectIdsMaleVariantOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectIdsMaleVariantOffset.Value, 0);
	}

	public static VectorOffset CreateEffectIdsMaleVariantVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectIdsMaleVariantVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectIdsMaleVariantVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectIdsMaleVariantVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEffectIdsMaleVariantVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IActorInitialEffect> EndIActorInitialEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorInitialEffect>(builder.EndTable());
	}

	public IActorInitialEffectT UnPack()
	{
		IActorInitialEffectT actorInitialEffectT = new IActorInitialEffectT();
		UnPackTo(actorInitialEffectT);
		return actorInitialEffectT;
	}

	public void UnPackTo(IActorInitialEffectT _o)
	{
		_o.EffectIds = new List<int>();
		for (int i = 0; i < EffectIdsLength; i++)
		{
			_o.EffectIds.Add(EffectIds(i));
		}
		_o.EffectIdsMaleVariant = new List<int>();
		for (int j = 0; j < EffectIdsMaleVariantLength; j++)
		{
			_o.EffectIdsMaleVariant.Add(EffectIdsMaleVariant(j));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IActorInitialEffect> Pack(FlatBufferBuilder builder, IActorInitialEffectT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset effectIdsOffset = default;
		if (_o.EffectIds != null)
		{
			int[] data = _o.EffectIds.ToArray();
			effectIdsOffset = CreateEffectIdsVector(builder, data);
		}
		VectorOffset effectIdsMaleVariantOffset = default;
		if (_o.EffectIdsMaleVariant != null)
		{
			int[] data2 = _o.EffectIdsMaleVariant.ToArray();
			effectIdsMaleVariantOffset = CreateEffectIdsMaleVariantVector(builder, data2);
		}
		return CreateIActorInitialEffect(builder, effectIdsOffset, effectIdsMaleVariantOffset, _o.NullMask);
	}
}
