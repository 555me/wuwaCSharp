using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICheckFlowLookAt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOverrideLookAtType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOverrideLookAtType.CheckFlowLookAt;
			}
			return (EOverrideLookAtType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CheckFlowLookAtConfigsLength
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

	public static ICheckFlowLookAt GetRootAsICheckFlowLookAt(ByteBuffer _bb)
	{
		return GetRootAsICheckFlowLookAt(_bb, default);
	}

	public static ICheckFlowLookAt GetRootAsICheckFlowLookAt(ByteBuffer _bb, ICheckFlowLookAt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckFlowLookAt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICheckFlowLookAtConfig? CheckFlowLookAtConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ICheckFlowLookAtConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ICheckFlowLookAt> CreateICheckFlowLookAt(FlatBufferBuilder builder, EOverrideLookAtType Type = EOverrideLookAtType.CheckFlowLookAt, VectorOffset CheckFlowLookAtConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCheckFlowLookAtConfigs(builder, CheckFlowLookAtConfigsOffset);
		AddType(builder, Type);
		return EndICheckFlowLookAt(builder);
	}

	public static void StartICheckFlowLookAt(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EOverrideLookAtType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCheckFlowLookAtConfigs(FlatBufferBuilder builder, VectorOffset checkFlowLookAtConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, checkFlowLookAtConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateCheckFlowLookAtConfigsVector(FlatBufferBuilder builder, Offset<ICheckFlowLookAtConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckFlowLookAtConfigsVectorBlock(FlatBufferBuilder builder, Offset<ICheckFlowLookAtConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICheckFlowLookAtConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckFlowLookAtConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICheckFlowLookAtConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICheckFlowLookAtConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckFlowLookAtConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICheckFlowLookAtConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCheckFlowLookAtConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICheckFlowLookAt> EndICheckFlowLookAt(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckFlowLookAt>(builder.EndTable());
	}

	public ICheckFlowLookAtT UnPack()
	{
		ICheckFlowLookAtT checkFlowLookAtT = new ICheckFlowLookAtT();
		UnPackTo(checkFlowLookAtT);
		return checkFlowLookAtT;
	}

	public void UnPackTo(ICheckFlowLookAtT _o)
	{
		_o.Type = Type;
		_o.CheckFlowLookAtConfigs = new List<ICheckFlowLookAtConfigT>();
		for (int i = 0; i < CheckFlowLookAtConfigsLength; i++)
		{
			_o.CheckFlowLookAtConfigs.Add(CheckFlowLookAtConfigs(i).HasValue ? CheckFlowLookAtConfigs(i).Value.UnPack() : null);
		}
	}

	public static Offset<ICheckFlowLookAt> Pack(FlatBufferBuilder builder, ICheckFlowLookAtT _o)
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
		VectorOffset checkFlowLookAtConfigsOffset = default;
		if (_o.CheckFlowLookAtConfigs != null)
		{
			Offset<ICheckFlowLookAtConfig>[] array = new Offset<ICheckFlowLookAtConfig>[_o.CheckFlowLookAtConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICheckFlowLookAtConfig.Pack(builder, _o.CheckFlowLookAtConfigs[i]);
			}
			checkFlowLookAtConfigsOffset = CreateCheckFlowLookAtConfigsVector(builder, array);
		}
		return CreateICheckFlowLookAt(builder, _o.Type, checkFlowLookAtConfigsOffset);
	}
}
