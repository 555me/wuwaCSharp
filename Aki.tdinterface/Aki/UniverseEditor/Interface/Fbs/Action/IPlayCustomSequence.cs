using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayCustomSequence : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CustomSeqId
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

	public int WhoIdsLength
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

	public bool ResetCamera
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static IPlayCustomSequence GetRootAsIPlayCustomSequence(ByteBuffer _bb)
	{
		return GetRootAsIPlayCustomSequence(_bb, default);
	}

	public static IPlayCustomSequence GetRootAsIPlayCustomSequence(ByteBuffer _bb, IPlayCustomSequence obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayCustomSequence __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int WhoIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWhoIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetWhoIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IPlayCustomSequence> CreateIPlayCustomSequence(FlatBufferBuilder builder, int CustomSeqId = 0, VectorOffset WhoIdsOffset = default(VectorOffset), bool ResetCamera = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddWhoIds(builder, WhoIdsOffset);
		AddCustomSeqId(builder, CustomSeqId);
		AddNullMask(builder, NullMask);
		AddResetCamera(builder, ResetCamera);
		return EndIPlayCustomSequence(builder);
	}

	public static void StartIPlayCustomSequence(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddCustomSeqId(FlatBufferBuilder builder, int customSeqId)
	{
		builder.AddInt(0, customSeqId, 0);
	}

	public static void AddWhoIds(FlatBufferBuilder builder, VectorOffset whoIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, whoIdsOffset.Value, 0);
	}

	public static VectorOffset CreateWhoIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateWhoIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateWhoIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateWhoIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartWhoIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddResetCamera(FlatBufferBuilder builder, bool resetCamera)
	{
		builder.AddBool(2, resetCamera, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IPlayCustomSequence> EndIPlayCustomSequence(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayCustomSequence>(builder.EndTable());
	}

	public IPlayCustomSequenceT UnPack()
	{
		IPlayCustomSequenceT playCustomSequenceT = new IPlayCustomSequenceT();
		UnPackTo(playCustomSequenceT);
		return playCustomSequenceT;
	}

	public void UnPackTo(IPlayCustomSequenceT _o)
	{
		_o.CustomSeqId = CustomSeqId;
		_o.WhoIds = new List<int>();
		for (int i = 0; i < WhoIdsLength; i++)
		{
			_o.WhoIds.Add(WhoIds(i));
		}
		_o.ResetCamera = ResetCamera;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayCustomSequence> Pack(FlatBufferBuilder builder, IPlayCustomSequenceT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset whoIdsOffset = default;
		if (_o.WhoIds != null)
		{
			int[] data = _o.WhoIds.ToArray();
			whoIdsOffset = CreateWhoIdsVector(builder, data);
		}
		return CreateIPlayCustomSequence(builder, _o.CustomSeqId, whoIdsOffset, _o.ResetCamera, _o.NullMask);
	}
}
