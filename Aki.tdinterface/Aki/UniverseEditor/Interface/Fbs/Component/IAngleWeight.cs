using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAngleWeight : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillSearchTargetCfg Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillSearchTargetCfg.AngleWeight;
			}
			return (EExploreSkillSearchTargetCfg)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AngleWeightLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAngleWeight GetRootAsIAngleWeight(ByteBuffer _bb)
	{
		return GetRootAsIAngleWeight(_bb, default);
	}

	public static IAngleWeight GetRootAsIAngleWeight(ByteBuffer _bb, IAngleWeight obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAngleWeight __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityAngleWeight? AngleWeight(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityAngleWeight).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IAngleWeight> CreateIAngleWeight(FlatBufferBuilder builder, EExploreSkillSearchTargetCfg Type = EExploreSkillSearchTargetCfg.AngleWeight, VectorOffset AngleWeightOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAngleWeight(builder, AngleWeightOffset);
		AddType(builder, Type);
		return EndIAngleWeight(builder);
	}

	public static void StartIAngleWeight(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreSkillSearchTargetCfg type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAngleWeight(FlatBufferBuilder builder, VectorOffset angleWeightOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, angleWeightOffset.Value, 0);
	}

	public static VectorOffset CreateAngleWeightVector(FlatBufferBuilder builder, Offset<IEntityAngleWeight>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAngleWeightVectorBlock(FlatBufferBuilder builder, Offset<IEntityAngleWeight>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityAngleWeight>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAngleWeightVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityAngleWeight>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityAngleWeight>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAngleWeightVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityAngleWeight>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAngleWeightVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IAngleWeight> EndIAngleWeight(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAngleWeight>(builder.EndTable());
	}

	public IAngleWeightT UnPack()
	{
		IAngleWeightT angleWeightT = new IAngleWeightT();
		UnPackTo(angleWeightT);
		return angleWeightT;
	}

	public void UnPackTo(IAngleWeightT _o)
	{
		_o.Type = Type;
		_o.AngleWeight = new List<IEntityAngleWeightT>();
		for (int i = 0; i < AngleWeightLength; i++)
		{
			_o.AngleWeight.Add(AngleWeight(i).HasValue ? AngleWeight(i).Value.UnPack() : null);
		}
	}

	public static Offset<IAngleWeight> Pack(FlatBufferBuilder builder, IAngleWeightT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset angleWeightOffset = default;
		if (_o.AngleWeight != null)
		{
			Offset<IEntityAngleWeight>[] array = new Offset<IEntityAngleWeight>[_o.AngleWeight.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityAngleWeight.Pack(builder, _o.AngleWeight[i]);
			}
			angleWeightOffset = CreateAngleWeightVector(builder, array);
		}
		return CreateIAngleWeight(builder, _o.Type, angleWeightOffset);
	}
}
