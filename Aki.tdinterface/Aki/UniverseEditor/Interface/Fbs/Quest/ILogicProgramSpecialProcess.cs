using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ILogicProgramSpecialProcess : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SpecialProcessListLength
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

	public static ILogicProgramSpecialProcess GetRootAsILogicProgramSpecialProcess(ByteBuffer _bb)
	{
		return GetRootAsILogicProgramSpecialProcess(_bb, default);
	}

	public static ILogicProgramSpecialProcess GetRootAsILogicProgramSpecialProcess(ByteBuffer _bb, ILogicProgramSpecialProcess obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILogicProgramSpecialProcess __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDisableUro? SpecialProcessList(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IDisableUro).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILogicProgramSpecialProcess> CreateILogicProgramSpecialProcess(FlatBufferBuilder builder, VectorOffset SpecialProcessListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddSpecialProcessList(builder, SpecialProcessListOffset);
		return EndILogicProgramSpecialProcess(builder);
	}

	public static void StartILogicProgramSpecialProcess(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddSpecialProcessList(FlatBufferBuilder builder, VectorOffset specialProcessListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, specialProcessListOffset.Value, 0);
	}

	public static VectorOffset CreateSpecialProcessListVector(FlatBufferBuilder builder, Offset<IDisableUro>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecialProcessListVectorBlock(FlatBufferBuilder builder, Offset<IDisableUro>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDisableUro>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecialProcessListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDisableUro>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDisableUro>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecialProcessListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDisableUro>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSpecialProcessListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILogicProgramSpecialProcess> EndILogicProgramSpecialProcess(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILogicProgramSpecialProcess>(builder.EndTable());
	}

	public ILogicProgramSpecialProcessT UnPack()
	{
		ILogicProgramSpecialProcessT logicProgramSpecialProcessT = new ILogicProgramSpecialProcessT();
		UnPackTo(logicProgramSpecialProcessT);
		return logicProgramSpecialProcessT;
	}

	public void UnPackTo(ILogicProgramSpecialProcessT _o)
	{
		_o.SpecialProcessList = new List<IDisableUroT>();
		for (int i = 0; i < SpecialProcessListLength; i++)
		{
			_o.SpecialProcessList.Add(SpecialProcessList(i).HasValue ? SpecialProcessList(i).Value.UnPack() : null);
		}
	}

	public static Offset<ILogicProgramSpecialProcess> Pack(FlatBufferBuilder builder, ILogicProgramSpecialProcessT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset specialProcessListOffset = default;
		if (_o.SpecialProcessList != null)
		{
			Offset<IDisableUro>[] array = new Offset<IDisableUro>[_o.SpecialProcessList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDisableUro.Pack(builder, _o.SpecialProcessList[i]);
			}
			specialProcessListOffset = CreateSpecialProcessListVector(builder, array);
		}
		return CreateILogicProgramSpecialProcess(builder, specialProcessListOffset);
	}
}
