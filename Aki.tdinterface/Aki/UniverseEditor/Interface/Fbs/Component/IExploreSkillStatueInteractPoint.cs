using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillStatueInteractPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return (EExploreSkillInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float PullTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int HangingPointListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExploreSkillStatueInteractPoint GetRootAsIExploreSkillStatueInteractPoint(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillStatueInteractPoint(_bb, default);
	}

	public static IExploreSkillStatueInteractPoint GetRootAsIExploreSkillStatueInteractPoint(ByteBuffer _bb, IExploreSkillStatueInteractPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillStatueInteractPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string HangingPointList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IExploreSkillStatueInteractPoint> CreateIExploreSkillStatueInteractPoint(FlatBufferBuilder builder, EExploreSkillInteractType Type = EExploreSkillInteractType.PullGiant, float PullTime = 0f, VectorOffset HangingPointListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddHangingPointList(builder, HangingPointListOffset);
		AddPullTime(builder, PullTime);
		AddType(builder, Type);
		return EndIExploreSkillStatueInteractPoint(builder);
	}

	public static void StartIExploreSkillStatueInteractPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreSkillInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPullTime(FlatBufferBuilder builder, float pullTime)
	{
		builder.AddFloat(1, pullTime, 0.0);
	}

	public static void AddHangingPointList(FlatBufferBuilder builder, VectorOffset hangingPointListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, hangingPointListOffset.Value, 0);
	}

	public static VectorOffset CreateHangingPointListVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHangingPointListVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHangingPointListVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHangingPointListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHangingPointListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IExploreSkillStatueInteractPoint> EndIExploreSkillStatueInteractPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExploreSkillStatueInteractPoint>(builder.EndTable());
	}

	public IExploreSkillStatueInteractPointT UnPack()
	{
		IExploreSkillStatueInteractPointT exploreSkillStatueInteractPointT = new IExploreSkillStatueInteractPointT();
		UnPackTo(exploreSkillStatueInteractPointT);
		return exploreSkillStatueInteractPointT;
	}

	public void UnPackTo(IExploreSkillStatueInteractPointT _o)
	{
		_o.Type = Type;
		_o.PullTime = PullTime;
		_o.HangingPointList = new List<string>();
		for (int i = 0; i < HangingPointListLength; i++)
		{
			_o.HangingPointList.Add(HangingPointList(i));
		}
	}

	public static Offset<IExploreSkillStatueInteractPoint> Pack(FlatBufferBuilder builder, IExploreSkillStatueInteractPointT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset hangingPointListOffset = default;
		if (_o.HangingPointList != null)
		{
			StringOffset[] array = new StringOffset[_o.HangingPointList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.HangingPointList[i]);
			}
			hangingPointListOffset = CreateHangingPointListVector(builder, array);
		}
		return CreateIExploreSkillStatueInteractPoint(builder, _o.Type, _o.PullTime, hangingPointListOffset);
	}
}
