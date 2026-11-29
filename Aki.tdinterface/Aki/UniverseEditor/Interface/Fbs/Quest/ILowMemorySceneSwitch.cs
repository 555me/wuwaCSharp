using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ILowMemorySceneSwitch : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecialProcess Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecialProcess.LowMemorySceneSwitch;
			}
			return (ESpecialProcess)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OperationsTypeLength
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

	public int OperationsLength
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

	public static ILowMemorySceneSwitch GetRootAsILowMemorySceneSwitch(ByteBuffer _bb)
	{
		return GetRootAsILowMemorySceneSwitch(_bb, default);
	}

	public static ILowMemorySceneSwitch GetRootAsILowMemorySceneSwitch(ByteBuffer _bb, ILowMemorySceneSwitch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILowMemorySceneSwitch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TOperation OperationsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return TOperation.NONE;
		}
		return (TOperation)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TOperation> GetOperationsTypeBytes()
	{
		return __p.__vector_as_span<TOperation>(6, 1);
	}

	public TOperation[] GetOperationsTypeArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TOperation[] array = new TOperation[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TOperation)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Operations<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ILowMemorySceneSwitch> CreateILowMemorySceneSwitch(FlatBufferBuilder builder, ESpecialProcess Type = ESpecialProcess.LowMemorySceneSwitch, VectorOffset Operations_typeOffset = default(VectorOffset), VectorOffset OperationsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddOperations(builder, OperationsOffset);
		AddOperationsType(builder, Operations_typeOffset);
		AddType(builder, Type);
		return EndILowMemorySceneSwitch(builder);
	}

	public static void StartILowMemorySceneSwitch(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecialProcess type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOperationsType(FlatBufferBuilder builder, VectorOffset operationsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, operationsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateOperationsTypeVector(FlatBufferBuilder builder, TOperation[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOperationsTypeVectorBlock(FlatBufferBuilder builder, TOperation[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TOperation>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOperationsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TOperation> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TOperation>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOperationsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TOperation>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOperationsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddOperations(FlatBufferBuilder builder, VectorOffset operationsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, operationsOffset.Value, 0);
	}

	public static VectorOffset CreateOperationsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOperationsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOperationsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOperationsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOperationsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILowMemorySceneSwitch> EndILowMemorySceneSwitch(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILowMemorySceneSwitch>(builder.EndTable());
	}

	public ILowMemorySceneSwitchT UnPack()
	{
		ILowMemorySceneSwitchT lowMemorySceneSwitchT = new ILowMemorySceneSwitchT();
		UnPackTo(lowMemorySceneSwitchT);
		return lowMemorySceneSwitchT;
	}

	public void UnPackTo(ILowMemorySceneSwitchT _o)
	{
		_o.Type = Type;
		_o.Operations = new List<TOperationUnion>();
		for (int i = 0; i < OperationsLength; i++)
		{
			TOperationUnion tOperationUnion = new TOperationUnion();
			tOperationUnion.Type = OperationsType(i);
			switch (OperationsType(i))
			{
			case TOperation.IAssignLoadingBackground:
				tOperationUnion.Value = (this.Operations<IAssignLoadingBackground>(i).HasValue ? this.Operations<IAssignLoadingBackground>(i).Value.UnPack() : null);
				break;
			case TOperation.IDisableHLOD:
				tOperationUnion.Value = (this.Operations<IDisableHLOD>(i).HasValue ? this.Operations<IDisableHLOD>(i).Value.UnPack() : null);
				break;
			}
			_o.Operations.Add(tOperationUnion);
		}
	}

	public static Offset<ILowMemorySceneSwitch> Pack(FlatBufferBuilder builder, ILowMemorySceneSwitchT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset operations_typeOffset = default;
		if (_o.Operations != null)
		{
			TOperation[] array = new TOperation[_o.Operations.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Operations[i].Type;
			}
			operations_typeOffset = CreateOperationsTypeVector(builder, array);
		}
		VectorOffset operationsOffset = default;
		if (_o.Operations != null)
		{
			int[] array2 = new int[_o.Operations.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TOperationUnion.Pack(builder, _o.Operations[j]);
			}
			operationsOffset = CreateOperationsVector(builder, array2);
		}
		return CreateILowMemorySceneSwitch(builder, _o.Type, operations_typeOffset, operationsOffset);
	}
}
