using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResOpDoneRequest)]
public sealed class RogueResOpDoneRequest : IMessage<RogueResOpDoneRequest>, IMessage, IEquatable<RogueResOpDoneRequest>, IDeepCloneable<RogueResOpDoneRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 6;

	private int incId_;

	public const int ClientSelectIdFieldNumber = 12;

	private int clientSelectId_;

	public const int ClientSelectIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_clientSelectIds_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> clientSelectIds_ = new RepeatedField<int>();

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ClientSelectIds => clientSelectIds_;

	public static RogueResOpDoneRequest Create()
	{
		return new RogueResOpDoneRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResOpDoneRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResOpDoneRequest(RogueResOpDoneRequest other)
		: this()
	{
		incId_ = other.incId_;
		clientSelectId_ = other.clientSelectId_;
		clientSelectIds_ = other.clientSelectIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResOpDoneRequest Clone()
	{
		return new RogueResOpDoneRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResOpDoneRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResOpDoneRequest other)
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
		if (ClientSelectId != other.ClientSelectId)
		{
			return false;
		}
		if (!clientSelectIds_.Equals(other.clientSelectIds_))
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
		if (ClientSelectId != 0)
		{
			num ^= ClientSelectId.GetHashCode();
		}
		num ^= ((object)clientSelectIds_).GetHashCode();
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
		if (IncId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(IncId);
		}
		if (ClientSelectId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ClientSelectId);
		}
		clientSelectIds_.WriteTo(ref output, _repeated_clientSelectIds_codec);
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
		if (ClientSelectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClientSelectId);
		}
		num += clientSelectIds_.CalculateSize(_repeated_clientSelectIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResOpDoneRequest other)
	{
		if (other != null)
		{
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			if (other.ClientSelectId != 0)
			{
				ClientSelectId = other.ClientSelectId;
			}
			clientSelectIds_.Add((IEnumerable<int>)other.clientSelectIds_);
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
				IncId = input.ReadInt32();
				break;
			case 96u:
				ClientSelectId = input.ReadInt32();
				break;
			case 104u:
			case 106u:
				clientSelectIds_.AddEntriesFrom(ref input, _repeated_clientSelectIds_codec);
				break;
			}
		}
	}
}
