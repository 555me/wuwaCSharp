using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICheckGearHit : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int HitIndex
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

	public int AffectIndexLength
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

	public EGearHitAffectType AffectType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EGearHitAffectType.ChangeNextState;
			}
			return (EGearHitAffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckGearHit GetRootAsICheckGearHit(ByteBuffer _bb)
	{
		return GetRootAsICheckGearHit(_bb, default);
	}

	public static ICheckGearHit GetRootAsICheckGearHit(ByteBuffer _bb, ICheckGearHit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckGearHit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int AffectIndex(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAffectIndexBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetAffectIndexArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<ICheckGearHit> CreateICheckGearHit(FlatBufferBuilder builder, int HitIndex = 0, VectorOffset AffectIndexOffset = default(VectorOffset), EGearHitAffectType AffectType = EGearHitAffectType.ChangeNextState)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAffectIndex(builder, AffectIndexOffset);
		AddHitIndex(builder, HitIndex);
		AddAffectType(builder, AffectType);
		return EndICheckGearHit(builder);
	}

	public static void StartICheckGearHit(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddHitIndex(FlatBufferBuilder builder, int hitIndex)
	{
		builder.AddInt(0, hitIndex, 0);
	}

	public static void AddAffectIndex(FlatBufferBuilder builder, VectorOffset affectIndexOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, affectIndexOffset.Value, 0);
	}

	public static VectorOffset CreateAffectIndexVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAffectIndexVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAffectIndexVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAffectIndexVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAffectIndexVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAffectType(FlatBufferBuilder builder, EGearHitAffectType affectType)
	{
		builder.AddByte(2, (byte)affectType, (byte)0);
	}

	public static Offset<ICheckGearHit> EndICheckGearHit(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckGearHit>(builder.EndTable());
	}

	public ICheckGearHitT UnPack()
	{
		ICheckGearHitT checkGearHitT = new ICheckGearHitT();
		UnPackTo(checkGearHitT);
		return checkGearHitT;
	}

	public void UnPackTo(ICheckGearHitT _o)
	{
		_o.HitIndex = HitIndex;
		_o.AffectIndex = new List<int>();
		for (int i = 0; i < AffectIndexLength; i++)
		{
			_o.AffectIndex.Add(AffectIndex(i));
		}
		_o.AffectType = AffectType;
	}

	public static Offset<ICheckGearHit> Pack(FlatBufferBuilder builder, ICheckGearHitT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset affectIndexOffset = default;
		if (_o.AffectIndex != null)
		{
			int[] data = _o.AffectIndex.ToArray();
			affectIndexOffset = CreateAffectIndexVector(builder, data);
		}
		return CreateICheckGearHit(builder, _o.HitIndex, affectIndexOffset, _o.AffectType);
	}
}
