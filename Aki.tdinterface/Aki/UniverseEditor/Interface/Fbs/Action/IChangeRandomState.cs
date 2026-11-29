using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeRandomState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int StateIdsLength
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

	public static IChangeRandomState GetRootAsIChangeRandomState(ByteBuffer _bb)
	{
		return GetRootAsIChangeRandomState(_bb, default);
	}

	public static IChangeRandomState GetRootAsIChangeRandomState(ByteBuffer _bb, IChangeRandomState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeRandomState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int StateIds(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetStateIdsBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetStateIdsArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public static Offset<IChangeRandomState> CreateIChangeRandomState(FlatBufferBuilder builder, VectorOffset StateIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddStateIds(builder, StateIdsOffset);
		return EndIChangeRandomState(builder);
	}

	public static void StartIChangeRandomState(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddStateIds(FlatBufferBuilder builder, VectorOffset stateIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateIdsOffset.Value, 0);
	}

	public static VectorOffset CreateStateIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStateIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStateIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IChangeRandomState> EndIChangeRandomState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeRandomState>(builder.EndTable());
	}

	public IChangeRandomStateT UnPack()
	{
		IChangeRandomStateT changeRandomStateT = new IChangeRandomStateT();
		UnPackTo(changeRandomStateT);
		return changeRandomStateT;
	}

	public void UnPackTo(IChangeRandomStateT _o)
	{
		_o.StateIds = new List<int>();
		for (int i = 0; i < StateIdsLength; i++)
		{
			_o.StateIds.Add(StateIds(i));
		}
	}

	public static Offset<IChangeRandomState> Pack(FlatBufferBuilder builder, IChangeRandomStateT _o)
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
		VectorOffset stateIdsOffset = default;
		if (_o.StateIds != null)
		{
			int[] data = _o.StateIds.ToArray();
			stateIdsOffset = CreateStateIdsVector(builder, data);
		}
		return CreateIChangeRandomState(builder, stateIdsOffset);
	}
}
