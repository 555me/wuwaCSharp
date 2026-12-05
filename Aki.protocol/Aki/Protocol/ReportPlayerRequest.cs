using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ReportPlayerRequest)]
public sealed class ReportPlayerRequest : IMessage<ReportPlayerRequest>, IMessage, IEquatable<ReportPlayerRequest>, IDeepCloneable<ReportPlayerRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetPlayerIdFieldNumber = 9;

	private int targetPlayerId_;

	public const int ChatInfoFieldNumber = 7;

	private ReportChatInfo chatInfo_;

	public const int ReportReasonFieldNumber = 15;

	private int reportReason_;

	public const int ReportMessageFieldNumber = 8;

	private string reportMessage_ = "";

	public const int ReportSourceFieldNumber = 12;

	private int reportSource_;

	public const int TargetInfoFieldNumber = 2;

	private ReportTargetInfo targetInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetPlayerId
	{
		get
		{
			return targetPlayerId_;
		}
		set
		{
			targetPlayerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReportChatInfo ChatInfo
	{
		get
		{
			return chatInfo_;
		}
		set
		{
			chatInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReportReason
	{
		get
		{
			return reportReason_;
		}
		set
		{
			reportReason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ReportMessage
	{
		get
		{
			return reportMessage_;
		}
		set
		{
			reportMessage_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReportSource
	{
		get
		{
			return reportSource_;
		}
		set
		{
			reportSource_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReportTargetInfo TargetInfo
	{
		get
		{
			return targetInfo_;
		}
		set
		{
			targetInfo_ = value;
		}
	}

	public static ReportPlayerRequest Create()
	{
		return new ReportPlayerRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReportPlayerRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReportPlayerRequest(ReportPlayerRequest other)
		: this()
	{
		targetPlayerId_ = other.targetPlayerId_;
		chatInfo_ = ((other.chatInfo_ != null) ? other.chatInfo_.Clone() : null);
		reportReason_ = other.reportReason_;
		reportMessage_ = other.reportMessage_;
		reportSource_ = other.reportSource_;
		targetInfo_ = ((other.targetInfo_ != null) ? other.targetInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReportPlayerRequest Clone()
	{
		return new ReportPlayerRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ReportPlayerRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ReportPlayerRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetPlayerId != other.TargetPlayerId)
		{
			return false;
		}
		if (!object.Equals(ChatInfo, other.ChatInfo))
		{
			return false;
		}
		if (ReportReason != other.ReportReason)
		{
			return false;
		}
		if (ReportMessage != other.ReportMessage)
		{
			return false;
		}
		if (ReportSource != other.ReportSource)
		{
			return false;
		}
		if (!object.Equals(TargetInfo, other.TargetInfo))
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
		if (TargetPlayerId != 0)
		{
			num ^= TargetPlayerId.GetHashCode();
		}
		if (chatInfo_ != null)
		{
			num ^= ChatInfo.GetHashCode();
		}
		if (ReportReason != 0)
		{
			num ^= ReportReason.GetHashCode();
		}
		if (ReportMessage.Length != 0)
		{
			num ^= ReportMessage.GetHashCode();
		}
		if (ReportSource != 0)
		{
			num ^= ReportSource.GetHashCode();
		}
		if (targetInfo_ != null)
		{
			num ^= TargetInfo.GetHashCode();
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
		if (targetInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)TargetInfo);
		}
		if (chatInfo_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)ChatInfo);
		}
		if (ReportMessage.Length != 0)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(ReportMessage);
		}
		if (TargetPlayerId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(TargetPlayerId);
		}
		if (ReportSource != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ReportSource);
		}
		if (ReportReason != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(ReportReason);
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
		if (TargetPlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetPlayerId);
		}
		if (chatInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChatInfo);
		}
		if (ReportReason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReportReason);
		}
		if (ReportMessage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ReportMessage);
		}
		if (ReportSource != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReportSource);
		}
		if (targetInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TargetInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ReportPlayerRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TargetPlayerId != 0)
		{
			TargetPlayerId = other.TargetPlayerId;
		}
		if (other.chatInfo_ != null)
		{
			if (chatInfo_ == null)
			{
				ChatInfo = new ReportChatInfo();
			}
			ChatInfo.MergeFrom(other.ChatInfo);
		}
		if (other.ReportReason != 0)
		{
			ReportReason = other.ReportReason;
		}
		if (other.ReportMessage.Length != 0)
		{
			ReportMessage = other.ReportMessage;
		}
		if (other.ReportSource != 0)
		{
			ReportSource = other.ReportSource;
		}
		if (other.targetInfo_ != null)
		{
			if (targetInfo_ == null)
			{
				TargetInfo = new ReportTargetInfo();
			}
			TargetInfo.MergeFrom(other.TargetInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 18u:
				if (targetInfo_ == null)
				{
					TargetInfo = new ReportTargetInfo();
				}
				input.ReadMessage((IMessage)(object)TargetInfo);
				break;
			case 58u:
				if (chatInfo_ == null)
				{
					ChatInfo = new ReportChatInfo();
				}
				input.ReadMessage((IMessage)(object)ChatInfo);
				break;
			case 66u:
				ReportMessage = input.ReadString();
				break;
			case 72u:
				TargetPlayerId = input.ReadInt32();
				break;
			case 96u:
				ReportSource = input.ReadInt32();
				break;
			case 120u:
				ReportReason = input.ReadInt32();
				break;
			}
		}
	}
}
