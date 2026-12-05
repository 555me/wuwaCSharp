using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableExploreSkill : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool PlaceTemporaryTeleport
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsComplementary
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ExploreSkillListLength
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

	public static IDisableExploreSkill GetRootAsIDisableExploreSkill(ByteBuffer _bb)
	{
		return GetRootAsIDisableExploreSkill(_bb, default);
	}

	public static IDisableExploreSkill GetRootAsIDisableExploreSkill(ByteBuffer _bb, IDisableExploreSkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableExploreSkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EExploreSkillType ExploreSkillList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return EExploreSkillType.None;
		}
		return (EExploreSkillType)__p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<EExploreSkillType> GetExploreSkillListBytes()
	{
		return __p.__vector_as_span<EExploreSkillType>(8, 4);
	}

	public EExploreSkillType[] GetExploreSkillListArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EExploreSkillType[] array = new EExploreSkillType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EExploreSkillType)__p.bb.GetInt(num2 + i * 4);
		}
		return array;
	}

	public static Offset<IDisableExploreSkill> CreateIDisableExploreSkill(FlatBufferBuilder builder, bool PlaceTemporaryTeleport = false, bool IsComplementary = false, VectorOffset ExploreSkillListOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddExploreSkillList(builder, ExploreSkillListOffset);
		AddNullMask(builder, NullMask);
		AddIsComplementary(builder, IsComplementary);
		AddPlaceTemporaryTeleport(builder, PlaceTemporaryTeleport);
		return EndIDisableExploreSkill(builder);
	}

	public static void StartIDisableExploreSkill(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddPlaceTemporaryTeleport(FlatBufferBuilder builder, bool placeTemporaryTeleport)
	{
		builder.AddBool(0, placeTemporaryTeleport, false);
	}

	public static void AddIsComplementary(FlatBufferBuilder builder, bool isComplementary)
	{
		builder.AddBool(1, isComplementary, false);
	}

	public static void AddExploreSkillList(FlatBufferBuilder builder, VectorOffset exploreSkillListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, exploreSkillListOffset.Value, 0);
	}

	public static VectorOffset CreateExploreSkillListVector(FlatBufferBuilder builder, EExploreSkillType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt((int)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExploreSkillListVectorBlock(FlatBufferBuilder builder, EExploreSkillType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<EExploreSkillType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExploreSkillListVectorBlock(FlatBufferBuilder builder, ArraySegment<EExploreSkillType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<EExploreSkillType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExploreSkillListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EExploreSkillType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExploreSkillListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDisableExploreSkill> EndIDisableExploreSkill(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisableExploreSkill>(builder.EndTable());
	}

	public IDisableExploreSkillT UnPack()
	{
		IDisableExploreSkillT disableExploreSkillT = new IDisableExploreSkillT();
		UnPackTo(disableExploreSkillT);
		return disableExploreSkillT;
	}

	public void UnPackTo(IDisableExploreSkillT _o)
	{
		_o.PlaceTemporaryTeleport = PlaceTemporaryTeleport;
		_o.IsComplementary = IsComplementary;
		_o.ExploreSkillList = new List<EExploreSkillType>();
		for (int i = 0; i < ExploreSkillListLength; i++)
		{
			_o.ExploreSkillList.Add(ExploreSkillList(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IDisableExploreSkill> Pack(FlatBufferBuilder builder, IDisableExploreSkillT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset exploreSkillListOffset = default;
		if (_o.ExploreSkillList != null)
		{
			EExploreSkillType[] data = _o.ExploreSkillList.ToArray();
			exploreSkillListOffset = CreateExploreSkillListVector(builder, data);
		}
		return CreateIDisableExploreSkill(builder, _o.PlaceTemporaryTeleport, _o.IsComplementary, exploreSkillListOffset, _o.NullMask);
	}
}
