using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IGramophoneCheckCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonMatchType CheckType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonMatchType.MatchAll;
			}
			return (ECommonMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PlayListLength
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

	public static IGramophoneCheckCondition GetRootAsIGramophoneCheckCondition(ByteBuffer _bb)
	{
		return GetRootAsIGramophoneCheckCondition(_bb, default);
	}

	public static IGramophoneCheckCondition GetRootAsIGramophoneCheckCondition(ByteBuffer _bb, IGramophoneCheckCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGramophoneCheckCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PlayList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPlayListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetPlayListArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IGramophoneCheckCondition> CreateIGramophoneCheckCondition(FlatBufferBuilder builder, ECommonMatchType CheckType = ECommonMatchType.MatchAll, VectorOffset PlayListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPlayList(builder, PlayListOffset);
		AddCheckType(builder, CheckType);
		return EndIGramophoneCheckCondition(builder);
	}

	public static void StartIGramophoneCheckCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCheckType(FlatBufferBuilder builder, ECommonMatchType checkType)
	{
		builder.AddByte(0, (byte)checkType, (byte)0);
	}

	public static void AddPlayList(FlatBufferBuilder builder, VectorOffset playListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, playListOffset.Value, 0);
	}

	public static VectorOffset CreatePlayListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPlayListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IGramophoneCheckCondition> EndIGramophoneCheckCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGramophoneCheckCondition>(builder.EndTable());
	}

	public IGramophoneCheckConditionT UnPack()
	{
		IGramophoneCheckConditionT gramophoneCheckConditionT = new IGramophoneCheckConditionT();
		UnPackTo(gramophoneCheckConditionT);
		return gramophoneCheckConditionT;
	}

	public void UnPackTo(IGramophoneCheckConditionT _o)
	{
		_o.CheckType = CheckType;
		_o.PlayList = new List<int>();
		for (int i = 0; i < PlayListLength; i++)
		{
			_o.PlayList.Add(PlayList(i));
		}
	}

	public static Offset<IGramophoneCheckCondition> Pack(FlatBufferBuilder builder, IGramophoneCheckConditionT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset playListOffset = default;
		if (_o.PlayList != null)
		{
			int[] data = _o.PlayList.ToArray();
			playListOffset = CreatePlayListVector(builder, data);
		}
		return CreateIGramophoneCheckCondition(builder, _o.CheckType, playListOffset);
	}
}
