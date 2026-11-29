using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IManualOccupations : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOccupationActionType OccupationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOccupationActionType.Request;
			}
			return (EOccupationActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OccupationsLength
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

	public static IManualOccupations GetRootAsIManualOccupations(ByteBuffer _bb)
	{
		return GetRootAsIManualOccupations(_bb, default);
	}

	public static IManualOccupations GetRootAsIManualOccupations(ByteBuffer _bb, IManualOccupations obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IManualOccupations __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string Occupations(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IManualOccupations> CreateIManualOccupations(FlatBufferBuilder builder, EOccupationActionType OccupationType = EOccupationActionType.Request, VectorOffset OccupationsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOccupations(builder, OccupationsOffset);
		AddOccupationType(builder, OccupationType);
		return EndIManualOccupations(builder);
	}

	public static void StartIManualOccupations(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddOccupationType(FlatBufferBuilder builder, EOccupationActionType occupationType)
	{
		builder.AddByte(0, (byte)occupationType, (byte)0);
	}

	public static void AddOccupations(FlatBufferBuilder builder, VectorOffset occupationsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, occupationsOffset.Value, 0);
	}

	public static VectorOffset CreateOccupationsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOccupationsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOccupationsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOccupationsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOccupationsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IManualOccupations> EndIManualOccupations(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IManualOccupations>(builder.EndTable());
	}

	public IManualOccupationsT UnPack()
	{
		IManualOccupationsT manualOccupationsT = new IManualOccupationsT();
		UnPackTo(manualOccupationsT);
		return manualOccupationsT;
	}

	public void UnPackTo(IManualOccupationsT _o)
	{
		_o.OccupationType = OccupationType;
		_o.Occupations = new List<string>();
		for (int i = 0; i < OccupationsLength; i++)
		{
			_o.Occupations.Add(Occupations(i));
		}
	}

	public static Offset<IManualOccupations> Pack(FlatBufferBuilder builder, IManualOccupationsT _o)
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
		VectorOffset occupationsOffset = default;
		if (_o.Occupations != null)
		{
			StringOffset[] array = new StringOffset[_o.Occupations.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.Occupations[i]);
			}
			occupationsOffset = CreateOccupationsVector(builder, array);
		}
		return CreateIManualOccupations(builder, _o.OccupationType, occupationsOffset);
	}
}
