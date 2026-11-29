using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICircuitConnectLinkageGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETurntableConnectorDisk MainDisk
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETurntableConnectorDisk.Disk0;
			}
			return (ETurntableConnectorDisk)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LinkedDisksLength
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

	public static ICircuitConnectLinkageGroup GetRootAsICircuitConnectLinkageGroup(ByteBuffer _bb)
	{
		return GetRootAsICircuitConnectLinkageGroup(_bb, default);
	}

	public static ICircuitConnectLinkageGroup GetRootAsICircuitConnectLinkageGroup(ByteBuffer _bb, ICircuitConnectLinkageGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircuitConnectLinkageGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ETurntableConnectorDisk LinkedDisks(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return ETurntableConnectorDisk.Disk0;
		}
		return (ETurntableConnectorDisk)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<ETurntableConnectorDisk> GetLinkedDisksBytes()
	{
		return __p.__vector_as_span<ETurntableConnectorDisk>(6, 1);
	}

	public ETurntableConnectorDisk[] GetLinkedDisksArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		ETurntableConnectorDisk[] array = new ETurntableConnectorDisk[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (ETurntableConnectorDisk)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<ICircuitConnectLinkageGroup> CreateICircuitConnectLinkageGroup(FlatBufferBuilder builder, ETurntableConnectorDisk MainDisk = ETurntableConnectorDisk.Disk0, VectorOffset LinkedDisksOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLinkedDisks(builder, LinkedDisksOffset);
		AddMainDisk(builder, MainDisk);
		return EndICircuitConnectLinkageGroup(builder);
	}

	public static void StartICircuitConnectLinkageGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMainDisk(FlatBufferBuilder builder, ETurntableConnectorDisk mainDisk)
	{
		builder.AddByte(0, (byte)mainDisk, (byte)0);
	}

	public static void AddLinkedDisks(FlatBufferBuilder builder, VectorOffset linkedDisksOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, linkedDisksOffset.Value, 0);
	}

	public static VectorOffset CreateLinkedDisksVector(FlatBufferBuilder builder, ETurntableConnectorDisk[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLinkedDisksVectorBlock(FlatBufferBuilder builder, ETurntableConnectorDisk[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<ETurntableConnectorDisk>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLinkedDisksVectorBlock(FlatBufferBuilder builder, ArraySegment<ETurntableConnectorDisk> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<ETurntableConnectorDisk>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLinkedDisksVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<ETurntableConnectorDisk>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLinkedDisksVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static Offset<ICircuitConnectLinkageGroup> EndICircuitConnectLinkageGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICircuitConnectLinkageGroup>(builder.EndTable());
	}

	public ICircuitConnectLinkageGroupT UnPack()
	{
		ICircuitConnectLinkageGroupT circuitConnectLinkageGroupT = new ICircuitConnectLinkageGroupT();
		UnPackTo(circuitConnectLinkageGroupT);
		return circuitConnectLinkageGroupT;
	}

	public void UnPackTo(ICircuitConnectLinkageGroupT _o)
	{
		_o.MainDisk = MainDisk;
		_o.LinkedDisks = new List<ETurntableConnectorDisk>();
		for (int i = 0; i < LinkedDisksLength; i++)
		{
			_o.LinkedDisks.Add(LinkedDisks(i));
		}
	}

	public static Offset<ICircuitConnectLinkageGroup> Pack(FlatBufferBuilder builder, ICircuitConnectLinkageGroupT _o)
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
		VectorOffset linkedDisksOffset = default;
		if (_o.LinkedDisks != null)
		{
			ETurntableConnectorDisk[] data = _o.LinkedDisks.ToArray();
			linkedDisksOffset = CreateLinkedDisksVector(builder, data);
		}
		return CreateICircuitConnectLinkageGroup(builder, _o.MainDisk, linkedDisksOffset);
	}
}
