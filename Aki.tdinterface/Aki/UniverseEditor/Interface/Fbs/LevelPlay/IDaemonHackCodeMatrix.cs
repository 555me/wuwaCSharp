using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDaemonHackCodeMatrix : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MatrixSize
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

	public int PresetCodesLength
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

	public static IDaemonHackCodeMatrix GetRootAsIDaemonHackCodeMatrix(ByteBuffer _bb)
	{
		return GetRootAsIDaemonHackCodeMatrix(_bb, default);
	}

	public static IDaemonHackCodeMatrix GetRootAsIDaemonHackCodeMatrix(ByteBuffer _bb, IDaemonHackCodeMatrix obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDaemonHackCodeMatrix __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDaemonHackPresetCode? PresetCodes(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IDaemonHackPresetCode).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDaemonHackCodeMatrix> CreateIDaemonHackCodeMatrix(FlatBufferBuilder builder, int MatrixSize = 0, VectorOffset PresetCodesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPresetCodes(builder, PresetCodesOffset);
		AddMatrixSize(builder, MatrixSize);
		return EndIDaemonHackCodeMatrix(builder);
	}

	public static void StartIDaemonHackCodeMatrix(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMatrixSize(FlatBufferBuilder builder, int matrixSize)
	{
		builder.AddInt(0, matrixSize, 0);
	}

	public static void AddPresetCodes(FlatBufferBuilder builder, VectorOffset presetCodesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, presetCodesOffset.Value, 0);
	}

	public static VectorOffset CreatePresetCodesVector(FlatBufferBuilder builder, Offset<IDaemonHackPresetCode>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePresetCodesVectorBlock(FlatBufferBuilder builder, Offset<IDaemonHackPresetCode>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDaemonHackPresetCode>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePresetCodesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDaemonHackPresetCode>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDaemonHackPresetCode>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePresetCodesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDaemonHackPresetCode>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPresetCodesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IDaemonHackCodeMatrix> EndIDaemonHackCodeMatrix(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDaemonHackCodeMatrix>(builder.EndTable());
	}

	public IDaemonHackCodeMatrixT UnPack()
	{
		IDaemonHackCodeMatrixT daemonHackCodeMatrixT = new IDaemonHackCodeMatrixT();
		UnPackTo(daemonHackCodeMatrixT);
		return daemonHackCodeMatrixT;
	}

	public void UnPackTo(IDaemonHackCodeMatrixT _o)
	{
		_o.MatrixSize = MatrixSize;
		_o.PresetCodes = new List<IDaemonHackPresetCodeT>();
		for (int i = 0; i < PresetCodesLength; i++)
		{
			_o.PresetCodes.Add(PresetCodes(i).HasValue ? PresetCodes(i).Value.UnPack() : null);
		}
	}

	public static Offset<IDaemonHackCodeMatrix> Pack(FlatBufferBuilder builder, IDaemonHackCodeMatrixT _o)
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
		VectorOffset presetCodesOffset = default;
		if (_o.PresetCodes != null)
		{
			Offset<IDaemonHackPresetCode>[] array = new Offset<IDaemonHackPresetCode>[_o.PresetCodes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDaemonHackPresetCode.Pack(builder, _o.PresetCodes[i]);
			}
			presetCodesOffset = CreatePresetCodesVector(builder, array);
		}
		return CreateIDaemonHackCodeMatrix(builder, _o.MatrixSize, presetCodesOffset);
	}
}
