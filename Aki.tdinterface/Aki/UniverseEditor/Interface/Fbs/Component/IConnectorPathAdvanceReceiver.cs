using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConnectorPathAdvanceReceiver : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ConnectedState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DisconnectedState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConnectorPathAdvanceReceiver GetRootAsIConnectorPathAdvanceReceiver(ByteBuffer _bb)
	{
		return GetRootAsIConnectorPathAdvanceReceiver(_bb, default);
	}

	public static IConnectorPathAdvanceReceiver GetRootAsIConnectorPathAdvanceReceiver(ByteBuffer _bb, IConnectorPathAdvanceReceiver obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConnectorPathAdvanceReceiver __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetConnectedStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetConnectedStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetDisconnectedStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDisconnectedStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IConnectorPathAdvanceReceiver> CreateIConnectorPathAdvanceReceiver(FlatBufferBuilder builder, StringOffset ConnectedStateOffset = default(StringOffset), StringOffset DisconnectedStateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDisconnectedState(builder, DisconnectedStateOffset);
		AddConnectedState(builder, ConnectedStateOffset);
		return EndIConnectorPathAdvanceReceiver(builder);
	}

	public static void StartIConnectorPathAdvanceReceiver(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddConnectedState(FlatBufferBuilder builder, StringOffset connectedStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, connectedStateOffset.Value, 0);
	}

	public static void AddDisconnectedState(FlatBufferBuilder builder, StringOffset disconnectedStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, disconnectedStateOffset.Value, 0);
	}

	public static Offset<IConnectorPathAdvanceReceiver> EndIConnectorPathAdvanceReceiver(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConnectorPathAdvanceReceiver>(builder.EndTable());
	}

	public IConnectorPathAdvanceReceiverT UnPack()
	{
		IConnectorPathAdvanceReceiverT connectorPathAdvanceReceiverT = new IConnectorPathAdvanceReceiverT();
		UnPackTo(connectorPathAdvanceReceiverT);
		return connectorPathAdvanceReceiverT;
	}

	public void UnPackTo(IConnectorPathAdvanceReceiverT _o)
	{
		_o.ConnectedState = ConnectedState;
		_o.DisconnectedState = DisconnectedState;
	}

	public static Offset<IConnectorPathAdvanceReceiver> Pack(FlatBufferBuilder builder, IConnectorPathAdvanceReceiverT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset connectedStateOffset = ((_o.ConnectedState == null) ? default(StringOffset) : builder.CreateString(_o.ConnectedState));
		StringOffset disconnectedStateOffset = ((_o.DisconnectedState == null) ? default(StringOffset) : builder.CreateString(_o.DisconnectedState));
		return CreateIConnectorPathAdvanceReceiver(builder, connectedStateOffset, disconnectedStateOffset);
	}
}
