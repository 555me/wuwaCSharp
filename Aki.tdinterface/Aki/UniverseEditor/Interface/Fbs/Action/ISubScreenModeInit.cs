using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISubScreenModeInit : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESubScreenOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESubScreenOperationType.Init;
			}
			return (ESubScreenOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int InitConfigsTypeLength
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

	public int InitConfigsLength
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

	public static ISubScreenModeInit GetRootAsISubScreenModeInit(ByteBuffer _bb)
	{
		return GetRootAsISubScreenModeInit(_bb, default);
	}

	public static ISubScreenModeInit GetRootAsISubScreenModeInit(ByteBuffer _bb, ISubScreenModeInit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubScreenModeInit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TSubScreenInitData InitConfigsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return TSubScreenInitData.NONE;
		}
		return (TSubScreenInitData)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TSubScreenInitData> GetInitConfigsTypeBytes()
	{
		return __p.__vector_as_span<TSubScreenInitData>(6, 1);
	}

	public TSubScreenInitData[] GetInitConfigsTypeArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TSubScreenInitData[] array = new TSubScreenInitData[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TSubScreenInitData)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? InitConfigs<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ISubScreenModeInit> CreateISubScreenModeInit(FlatBufferBuilder builder, ESubScreenOperationType Type = ESubScreenOperationType.Init, VectorOffset InitConfigs_typeOffset = default(VectorOffset), VectorOffset InitConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddInitConfigs(builder, InitConfigsOffset);
		AddInitConfigsType(builder, InitConfigs_typeOffset);
		AddType(builder, Type);
		return EndISubScreenModeInit(builder);
	}

	public static void StartISubScreenModeInit(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESubScreenOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddInitConfigsType(FlatBufferBuilder builder, VectorOffset initConfigsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, initConfigsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateInitConfigsTypeVector(FlatBufferBuilder builder, TSubScreenInitData[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInitConfigsTypeVectorBlock(FlatBufferBuilder builder, TSubScreenInitData[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TSubScreenInitData>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitConfigsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TSubScreenInitData> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TSubScreenInitData>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitConfigsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TSubScreenInitData>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInitConfigsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddInitConfigs(FlatBufferBuilder builder, VectorOffset initConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, initConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateInitConfigsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInitConfigsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInitConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISubScreenModeInit> EndISubScreenModeInit(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubScreenModeInit>(builder.EndTable());
	}

	public ISubScreenModeInitT UnPack()
	{
		ISubScreenModeInitT subScreenModeInitT = new ISubScreenModeInitT();
		UnPackTo(subScreenModeInitT);
		return subScreenModeInitT;
	}

	public void UnPackTo(ISubScreenModeInitT _o)
	{
		_o.Type = Type;
		_o.InitConfigs = new List<TSubScreenInitDataUnion>();
		for (int i = 0; i < InitConfigsLength; i++)
		{
			TSubScreenInitDataUnion tSubScreenInitDataUnion = new TSubScreenInitDataUnion();
			tSubScreenInitDataUnion.Type = InitConfigsType(i);
			switch (InitConfigsType(i))
			{
			case TSubScreenInitData.ISubScreenCustomInitData:
				tSubScreenInitDataUnion.Value = (this.InitConfigs<ISubScreenCustomInitData>(i).HasValue ? this.InitConfigs<ISubScreenCustomInitData>(i).Value.UnPack() : null);
				break;
			case TSubScreenInitData.ISubScreenPresetInitData:
				tSubScreenInitDataUnion.Value = (this.InitConfigs<ISubScreenPresetInitData>(i).HasValue ? this.InitConfigs<ISubScreenPresetInitData>(i).Value.UnPack() : null);
				break;
			}
			_o.InitConfigs.Add(tSubScreenInitDataUnion);
		}
	}

	public static Offset<ISubScreenModeInit> Pack(FlatBufferBuilder builder, ISubScreenModeInitT _o)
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
		VectorOffset initConfigs_typeOffset = default;
		if (_o.InitConfigs != null)
		{
			TSubScreenInitData[] array = new TSubScreenInitData[_o.InitConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.InitConfigs[i].Type;
			}
			initConfigs_typeOffset = CreateInitConfigsTypeVector(builder, array);
		}
		VectorOffset initConfigsOffset = default;
		if (_o.InitConfigs != null)
		{
			int[] array2 = new int[_o.InitConfigs.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TSubScreenInitDataUnion.Pack(builder, _o.InitConfigs[j]);
			}
			initConfigsOffset = CreateInitConfigsVector(builder, array2);
		}
		return CreateISubScreenModeInit(builder, _o.Type, initConfigs_typeOffset, initConfigsOffset);
	}
}
