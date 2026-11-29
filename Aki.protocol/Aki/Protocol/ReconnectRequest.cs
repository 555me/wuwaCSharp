using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ReconnectRequest)]
public sealed class ReconnectRequest : IMessage<ReconnectRequest>, IMessage, IEquatable<ReconnectRequest>, IDeepCloneable<ReconnectRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 1;

	private int playerId_;

	public const int LastSvrSeqNoFieldNumber = 2;

	private int lastSvrSeqNo_;

	public const int ReconnectTokenFieldNumber = 3;

	private string reconnectToken_ = "";

	public const int ReconnectTraceIdFieldNumber = 4;

	private string reconnectTraceId_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastSvrSeqNo
	{
		get
		{
			return lastSvrSeqNo_;
		}
		set
		{
			lastSvrSeqNo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ReconnectToken
	{
		get
		{
			return reconnectToken_;
		}
		set
		{
			reconnectToken_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ReconnectTraceId
	{
		get
		{
			return reconnectTraceId_;
		}
		set
		{
			reconnectTraceId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static ReconnectRequest Create()
	{
		return new ReconnectRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReconnectRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReconnectRequest(ReconnectRequest other)
		: this()
	{
		playerId_ = other.playerId_;
		lastSvrSeqNo_ = other.lastSvrSeqNo_;
		reconnectToken_ = other.reconnectToken_;
		reconnectTraceId_ = other.reconnectTraceId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReconnectRequest Clone()
	{
		return new ReconnectRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ReconnectRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ReconnectRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (LastSvrSeqNo != other.LastSvrSeqNo)
		{
			return false;
		}
		if (ReconnectToken != other.ReconnectToken)
		{
			return false;
		}
		if (ReconnectTraceId != other.ReconnectTraceId)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (LastSvrSeqNo != 0)
		{
			num ^= LastSvrSeqNo.GetHashCode();
		}
		if (ReconnectToken.Length != 0)
		{
			num ^= ReconnectToken.GetHashCode();
		}
		if (ReconnectTraceId.Length != 0)
		{
			num ^= ReconnectTraceId.GetHashCode();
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
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PlayerId);
		}
		if (LastSvrSeqNo != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LastSvrSeqNo);
		}
		if (ReconnectToken.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(ReconnectToken);
		}
		if (ReconnectTraceId.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(ReconnectTraceId);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (LastSvrSeqNo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastSvrSeqNo);
		}
		if (ReconnectToken.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ReconnectToken);
		}
		if (ReconnectTraceId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ReconnectTraceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ReconnectRequest other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.LastSvrSeqNo != 0)
			{
				LastSvrSeqNo = other.LastSvrSeqNo;
			}
			if (other.ReconnectToken.Length != 0)
			{
				ReconnectToken = other.ReconnectToken;
			}
			if (other.ReconnectTraceId.Length != 0)
			{
				ReconnectTraceId = other.ReconnectTraceId;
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
				PlayerId = input.ReadInt32();
				break;
			case 16u:
				LastSvrSeqNo = input.ReadInt32();
				break;
			case 26u:
				ReconnectToken = input.ReadString();
				break;
			case 34u:
				ReconnectTraceId = input.ReadString();
				break;
			}
		}
	}
}
