using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct ITurntableConnectorNormalDiskSockets : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETurntableConnectorDiskLayout Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETurntableConnectorDiskLayout.Normal;
			}
			return (ETurntableConnectorDiskLayout)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SocketsLength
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

	public static ITurntableConnectorNormalDiskSockets GetRootAsITurntableConnectorNormalDiskSockets(ByteBuffer _bb)
	{
		return GetRootAsITurntableConnectorNormalDiskSockets(_bb, default);
	}

	public static ITurntableConnectorNormalDiskSockets GetRootAsITurntableConnectorNormalDiskSockets(ByteBuffer _bb, ITurntableConnectorNormalDiskSockets obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITurntableConnectorNormalDiskSockets __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITurntableConnectorDiskSocket? Sockets(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ITurntableConnectorDiskSocket).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ITurntableConnectorNormalDiskSockets> CreateITurntableConnectorNormalDiskSockets(FlatBufferBuilder builder, ETurntableConnectorDiskLayout Type = ETurntableConnectorDiskLayout.Normal, VectorOffset SocketsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSockets(builder, SocketsOffset);
		AddType(builder, Type);
		return EndITurntableConnectorNormalDiskSockets(builder);
	}

	public static void StartITurntableConnectorNormalDiskSockets(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETurntableConnectorDiskLayout type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSockets(FlatBufferBuilder builder, VectorOffset socketsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, socketsOffset.Value, 0);
	}

	public static VectorOffset CreateSocketsVector(FlatBufferBuilder builder, Offset<ITurntableConnectorDiskSocket>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSocketsVectorBlock(FlatBufferBuilder builder, Offset<ITurntableConnectorDiskSocket>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITurntableConnectorDiskSocket>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSocketsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITurntableConnectorDiskSocket>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITurntableConnectorDiskSocket>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSocketsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITurntableConnectorDiskSocket>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSocketsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ITurntableConnectorNormalDiskSockets> EndITurntableConnectorNormalDiskSockets(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITurntableConnectorNormalDiskSockets>(builder.EndTable());
	}

	public ITurntableConnectorNormalDiskSocketsT UnPack()
	{
		ITurntableConnectorNormalDiskSocketsT turntableConnectorNormalDiskSocketsT = new ITurntableConnectorNormalDiskSocketsT();
		UnPackTo(turntableConnectorNormalDiskSocketsT);
		return turntableConnectorNormalDiskSocketsT;
	}

	public void UnPackTo(ITurntableConnectorNormalDiskSocketsT _o)
	{
		_o.Type = Type;
		_o.Sockets = new List<ITurntableConnectorDiskSocketT>();
		for (int i = 0; i < SocketsLength; i++)
		{
			_o.Sockets.Add(Sockets(i).HasValue ? Sockets(i).Value.UnPack() : null);
		}
	}

	public static Offset<ITurntableConnectorNormalDiskSockets> Pack(FlatBufferBuilder builder, ITurntableConnectorNormalDiskSocketsT _o)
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
		VectorOffset socketsOffset = default;
		if (_o.Sockets != null)
		{
			Offset<ITurntableConnectorDiskSocket>[] array = new Offset<ITurntableConnectorDiskSocket>[_o.Sockets.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ITurntableConnectorDiskSocket.Pack(builder, _o.Sockets[i]);
			}
			socketsOffset = CreateSocketsVector(builder, array);
		}
		return CreateITurntableConnectorNormalDiskSockets(builder, _o.Type, socketsOffset);
	}
}
