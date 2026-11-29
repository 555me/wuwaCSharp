using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ClientEntityInfoPb : IMessage<ClientEntityInfoPb>, IMessage, IEquatable<ClientEntityInfoPb>, IDeepCloneable<ClientEntityInfoPb>, IBufferMessage
{
	private static readonly MessageParser<ClientEntityInfoPb> _parser = new MessageParser<ClientEntityInfoPb>((Func<ClientEntityInfoPb>)(() => new ClientEntityInfoPb()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int EntityConfigIdFieldNumber = 1;

	private int entityConfigId_;

	public const int IncIdFieldNumber = 2;

	private static readonly long IncIdDefaultValue = 0L;

	private long incId_;

	public const int ServerRealExistFieldNumber = 3;

	private static readonly bool ServerRealExistDefaultValue = false;

	private bool serverRealExist_;

	public const int IsClientEntityConfigFieldNumber = 4;

	private bool isClientEntityConfig_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ClientEntityInfoPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityConfigId
	{
		get
		{
			return entityConfigId_;
		}
		set
		{
			entityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IncId
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return incId_;
			}
			return IncIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIncId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ServerRealExist
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return serverRealExist_;
			}
			return ServerRealExistDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			serverRealExist_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasServerRealExist => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsClientEntityConfig
	{
		get
		{
			return isClientEntityConfig_;
		}
		set
		{
			isClientEntityConfig_ = value;
		}
	}

	public static ClientEntityInfoPb Create()
	{
		return new ClientEntityInfoPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientEntityInfoPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientEntityInfoPb(ClientEntityInfoPb other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		entityConfigId_ = other.entityConfigId_;
		incId_ = other.incId_;
		serverRealExist_ = other.serverRealExist_;
		isClientEntityConfig_ = other.isClientEntityConfig_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientEntityInfoPb Clone()
	{
		return new ClientEntityInfoPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIncId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearServerRealExist()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ClientEntityInfoPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ClientEntityInfoPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityConfigId != other.EntityConfigId)
		{
			return false;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (ServerRealExist != other.ServerRealExist)
		{
			return false;
		}
		if (IsClientEntityConfig != other.IsClientEntityConfig)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntityConfigId != 0)
		{
			num ^= EntityConfigId.GetHashCode();
		}
		if (HasIncId)
		{
			num ^= IncId.GetHashCode();
		}
		if (HasServerRealExist)
		{
			num ^= ServerRealExist.GetHashCode();
		}
		if (IsClientEntityConfig)
		{
			num ^= IsClientEntityConfig.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (EntityConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(EntityConfigId);
		}
		if (HasIncId)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(IncId);
		}
		if (HasServerRealExist)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(ServerRealExist);
		}
		if (IsClientEntityConfig)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsClientEntityConfig);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityConfigId);
		}
		if (HasIncId)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IncId);
		}
		if (HasServerRealExist)
		{
			num += 2;
		}
		if (IsClientEntityConfig)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ClientEntityInfoPb other)
	{
		if (other != null)
		{
			if (other.EntityConfigId != 0)
			{
				EntityConfigId = other.EntityConfigId;
			}
			if (other.HasIncId)
			{
				IncId = other.IncId;
			}
			if (other.HasServerRealExist)
			{
				ServerRealExist = other.ServerRealExist;
			}
			if (other.IsClientEntityConfig)
			{
				IsClientEntityConfig = other.IsClientEntityConfig;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				EntityConfigId = input.ReadInt32();
				break;
			case 16u:
				IncId = input.ReadInt64();
				break;
			case 24u:
				ServerRealExist = input.ReadBool();
				break;
			case 32u:
				IsClientEntityConfig = input.ReadBool();
				break;
			}
		}
	}
}
