using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SurvivorsLockRequest)]
public sealed class SurvivorsLockRequest : IMessage<SurvivorsLockRequest>, IMessage, IEquatable<SurvivorsLockRequest>, IDeepCloneable<SurvivorsLockRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 15;

	private int incId_;

	public const int IsLockFieldNumber = 12;

	private bool isLock_;

	public const int ClientSelectIdFieldNumber = 6;

	private int clientSelectId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsLock
	{
		get
		{
			return isLock_;
		}
		set
		{
			isLock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ClientSelectId
	{
		get
		{
			return clientSelectId_;
		}
		set
		{
			clientSelectId_ = value;
		}
	}

	public static SurvivorsLockRequest Create()
	{
		return new SurvivorsLockRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsLockRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsLockRequest(SurvivorsLockRequest other)
		: this()
	{
		incId_ = other.incId_;
		isLock_ = other.isLock_;
		clientSelectId_ = other.clientSelectId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsLockRequest Clone()
	{
		return new SurvivorsLockRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsLockRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsLockRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (IsLock != other.IsLock)
		{
			return false;
		}
		if (ClientSelectId != other.ClientSelectId)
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
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (IsLock)
		{
			num ^= IsLock.GetHashCode();
		}
		if (ClientSelectId != 0)
		{
			num ^= ClientSelectId.GetHashCode();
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
		if (ClientSelectId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(ClientSelectId);
		}
		if (IsLock)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(IsLock);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(IncId);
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
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (IsLock)
		{
			num += 2;
		}
		if (ClientSelectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClientSelectId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsLockRequest other)
	{
		if (other != null)
		{
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			if (other.IsLock)
			{
				IsLock = other.IsLock;
			}
			if (other.ClientSelectId != 0)
			{
				ClientSelectId = other.ClientSelectId;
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
			case 48u:
				ClientSelectId = input.ReadInt32();
				break;
			case 96u:
				IsLock = input.ReadBool();
				break;
			case 120u:
				IncId = input.ReadInt32();
				break;
			}
		}
	}
}
