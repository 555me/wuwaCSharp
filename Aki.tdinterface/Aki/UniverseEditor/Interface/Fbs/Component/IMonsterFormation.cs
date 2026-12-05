using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterFormation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int FormationPosConfigLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMonsterFormation GetRootAsIMonsterFormation(ByteBuffer _bb)
	{
		return GetRootAsIMonsterFormation(_bb, default);
	}

	public static IMonsterFormation GetRootAsIMonsterFormation(ByteBuffer _bb, IMonsterFormation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterFormation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EMonsterMatchType FormationPosConfig(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return EMonsterMatchType.Normal;
		}
		return (EMonsterMatchType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EMonsterMatchType> GetFormationPosConfigBytes()
	{
		return __p.__vector_as_span<EMonsterMatchType>(4, 1);
	}

	public EMonsterMatchType[] GetFormationPosConfigArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EMonsterMatchType[] array = new EMonsterMatchType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EMonsterMatchType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<IMonsterFormation> CreateIMonsterFormation(FlatBufferBuilder builder, VectorOffset FormationPosConfigOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddFormationPosConfig(builder, FormationPosConfigOffset);
		return EndIMonsterFormation(builder);
	}

	public static void StartIMonsterFormation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddFormationPosConfig(FlatBufferBuilder builder, VectorOffset formationPosConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, formationPosConfigOffset.Value, 0);
	}

	public static VectorOffset CreateFormationPosConfigVector(FlatBufferBuilder builder, EMonsterMatchType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFormationPosConfigVectorBlock(FlatBufferBuilder builder, EMonsterMatchType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EMonsterMatchType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFormationPosConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<EMonsterMatchType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EMonsterMatchType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFormationPosConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EMonsterMatchType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFormationPosConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static Offset<IMonsterFormation> EndIMonsterFormation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterFormation>(builder.EndTable());
	}

	public IMonsterFormationT UnPack()
	{
		IMonsterFormationT monsterFormationT = new IMonsterFormationT();
		UnPackTo(monsterFormationT);
		return monsterFormationT;
	}

	public void UnPackTo(IMonsterFormationT _o)
	{
		_o.FormationPosConfig = new List<EMonsterMatchType>();
		for (int i = 0; i < FormationPosConfigLength; i++)
		{
			_o.FormationPosConfig.Add(FormationPosConfig(i));
		}
	}

	public static Offset<IMonsterFormation> Pack(FlatBufferBuilder builder, IMonsterFormationT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset formationPosConfigOffset = default;
		if (_o.FormationPosConfig != null)
		{
			EMonsterMatchType[] data = _o.FormationPosConfig.ToArray();
			formationPosConfigOffset = CreateFormationPosConfigVector(builder, data);
		}
		return CreateIMonsterFormation(builder, formationPosConfigOffset);
	}
}
