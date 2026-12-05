using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResetLevelPlay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ResetLevelPlayListLength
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

	public static IResetLevelPlay GetRootAsIResetLevelPlay(ByteBuffer _bb)
	{
		return GetRootAsIResetLevelPlay(_bb, default);
	}

	public static IResetLevelPlay GetRootAsIResetLevelPlay(ByteBuffer _bb, IResetLevelPlay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetLevelPlay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ResetLevelPlayList(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetResetLevelPlayListBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetResetLevelPlayListArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public static Offset<IResetLevelPlay> CreateIResetLevelPlay(FlatBufferBuilder builder, VectorOffset ResetLevelPlayListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddResetLevelPlayList(builder, ResetLevelPlayListOffset);
		return EndIResetLevelPlay(builder);
	}

	public static void StartIResetLevelPlay(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddResetLevelPlayList(FlatBufferBuilder builder, VectorOffset resetLevelPlayListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, resetLevelPlayListOffset.Value, 0);
	}

	public static VectorOffset CreateResetLevelPlayListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateResetLevelPlayListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateResetLevelPlayListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateResetLevelPlayListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartResetLevelPlayListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IResetLevelPlay> EndIResetLevelPlay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IResetLevelPlay>(builder.EndTable());
	}

	public IResetLevelPlayT UnPack()
	{
		IResetLevelPlayT resetLevelPlayT = new IResetLevelPlayT();
		UnPackTo(resetLevelPlayT);
		return resetLevelPlayT;
	}

	public void UnPackTo(IResetLevelPlayT _o)
	{
		_o.ResetLevelPlayList = new List<int>();
		for (int i = 0; i < ResetLevelPlayListLength; i++)
		{
			_o.ResetLevelPlayList.Add(ResetLevelPlayList(i));
		}
	}

	public static Offset<IResetLevelPlay> Pack(FlatBufferBuilder builder, IResetLevelPlayT _o)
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
		VectorOffset resetLevelPlayListOffset = default;
		if (_o.ResetLevelPlayList != null)
		{
			int[] data = _o.ResetLevelPlayList.ToArray();
			resetLevelPlayListOffset = CreateResetLevelPlayListVector(builder, data);
		}
		return CreateIResetLevelPlay(builder, resetLevelPlayListOffset);
	}
}
