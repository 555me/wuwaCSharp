using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NodeInfo : IMessage<NodeInfo>, IMessage, IEquatable<NodeInfo>, IDeepCloneable<NodeInfo>, IBufferMessage
{
	public enum ExtraInfoOneofCase
	{
		None = 0,
		ChildQuestNodeInfo = 2
	}

	private static readonly MessageParser<NodeInfo> _parser = new MessageParser<NodeInfo>((Func<NodeInfo>)(() => new NodeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int StatusFieldNumber = 1;

	private NodeStatus status_;

	public const int ChildQuestNodeInfoFieldNumber = 2;

	private object extraInfo_;

	private ExtraInfoOneofCase extraInfoCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NodeStatus Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChildQuestNodeInfo ChildQuestNodeInfo
	{
		get
		{
			if (extraInfoCase_ != ExtraInfoOneofCase.ChildQuestNodeInfo)
			{
				return null;
			}
			return (ChildQuestNodeInfo)extraInfo_;
		}
		set
		{
			extraInfo_ = value;
			extraInfoCase_ = ((value != null) ? ExtraInfoOneofCase.ChildQuestNodeInfo : ExtraInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExtraInfoOneofCase ExtraInfoCase => extraInfoCase_;

	public static NodeInfo Create()
	{
		return new NodeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NodeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NodeInfo(NodeInfo other)
		: this()
	{
		status_ = other.status_;
		if (other.ExtraInfoCase == ExtraInfoOneofCase.ChildQuestNodeInfo)
		{
			ChildQuestNodeInfo = other.ChildQuestNodeInfo.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NodeInfo Clone()
	{
		return new NodeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearExtraInfo()
	{
		extraInfoCase_ = ExtraInfoOneofCase.None;
		extraInfo_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NodeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NodeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Status != other.Status)
		{
			return false;
		}
		if (!object.Equals(ChildQuestNodeInfo, other.ChildQuestNodeInfo))
		{
			return false;
		}
		if (ExtraInfoCase != other.ExtraInfoCase)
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
		if (Status != NodeStatus.NotActive)
		{
			num ^= Status.GetHashCode();
		}
		if (extraInfoCase_ == ExtraInfoOneofCase.ChildQuestNodeInfo)
		{
			num ^= ChildQuestNodeInfo.GetHashCode();
		}
		num ^= (int)extraInfoCase_;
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
		if (Status != NodeStatus.NotActive)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Status);
		}
		if (extraInfoCase_ == ExtraInfoOneofCase.ChildQuestNodeInfo)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)ChildQuestNodeInfo);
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
		if (Status != NodeStatus.NotActive)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Status);
		}
		if (extraInfoCase_ == ExtraInfoOneofCase.ChildQuestNodeInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChildQuestNodeInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NodeInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Status != NodeStatus.NotActive)
		{
			Status = other.Status;
		}
		if (other.ExtraInfoCase == ExtraInfoOneofCase.ChildQuestNodeInfo)
		{
			if (ChildQuestNodeInfo == null)
			{
				ChildQuestNodeInfo = new ChildQuestNodeInfo();
			}
			ChildQuestNodeInfo.MergeFrom(other.ChildQuestNodeInfo);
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
			case 8u:
				Status = (NodeStatus)input.ReadEnum();
				break;
			case 18u:
			{
				ChildQuestNodeInfo childQuestNodeInfo = new ChildQuestNodeInfo();
				if (extraInfoCase_ == ExtraInfoOneofCase.ChildQuestNodeInfo)
				{
					childQuestNodeInfo.MergeFrom(ChildQuestNodeInfo);
				}
				input.ReadMessage((IMessage)(object)childQuestNodeInfo);
				ChildQuestNodeInfo = childQuestNodeInfo;
				break;
			}
			}
		}
	}
}
