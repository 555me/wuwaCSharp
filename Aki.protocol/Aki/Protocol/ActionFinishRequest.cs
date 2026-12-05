using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ActionFinishRequest)]
public sealed class ActionFinishRequest : IMessage<ActionFinishRequest>, IMessage, IEquatable<ActionFinishRequest>, IDeepCloneable<ActionFinishRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 3;

	private int playerId_;

	public const int IncIdFieldNumber = 5;

	private int incId_;

	public const int StartIndexFieldNumber = 14;

	private int startIndex_;

	public const int ErrorMsgFieldNumber = 1;

	private string errorMsg_ = "";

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
	public int StartIndex
	{
		get
		{
			return startIndex_;
		}
		set
		{
			startIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ErrorMsg
	{
		get
		{
			return errorMsg_;
		}
		set
		{
			errorMsg_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static ActionFinishRequest Create()
	{
		return new ActionFinishRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionFinishRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionFinishRequest(ActionFinishRequest other)
		: this()
	{
		playerId_ = other.playerId_;
		incId_ = other.incId_;
		startIndex_ = other.startIndex_;
		errorMsg_ = other.errorMsg_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionFinishRequest Clone()
	{
		return new ActionFinishRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ActionFinishRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ActionFinishRequest other)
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
		if (IncId != other.IncId)
		{
			return false;
		}
		if (StartIndex != other.StartIndex)
		{
			return false;
		}
		if (ErrorMsg != other.ErrorMsg)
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
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (StartIndex != 0)
		{
			num ^= StartIndex.GetHashCode();
		}
		if (ErrorMsg.Length != 0)
		{
			num ^= ErrorMsg.GetHashCode();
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
		if (ErrorMsg.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(ErrorMsg);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PlayerId);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(IncId);
		}
		if (StartIndex != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(StartIndex);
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
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (StartIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartIndex);
		}
		if (ErrorMsg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ErrorMsg);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ActionFinishRequest other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			if (other.StartIndex != 0)
			{
				StartIndex = other.StartIndex;
			}
			if (other.ErrorMsg.Length != 0)
			{
				ErrorMsg = other.ErrorMsg;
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
			case 10u:
				ErrorMsg = input.ReadString();
				break;
			case 24u:
				PlayerId = input.ReadInt32();
				break;
			case 40u:
				IncId = input.ReadInt32();
				break;
			case 112u:
				StartIndex = input.ReadInt32();
				break;
			}
		}
	}
}
