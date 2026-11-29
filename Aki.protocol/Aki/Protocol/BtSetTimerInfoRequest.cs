using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BtSetTimerInfoRequest)]
public sealed class BtSetTimerInfoRequest : IMessage<BtSetTimerInfoRequest>, IMessage, IEquatable<BtSetTimerInfoRequest>, IDeepCloneable<BtSetTimerInfoRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreeOwnerIdFieldNumber = 1;

	private int treeOwnerId_;

	public const int TreeIncIdFieldNumber = 7;

	private long treeIncId_;

	public const int TimerTypeFieldNumber = 11;

	private string timerType_ = "";

	public const int SetTypeFieldNumber = 9;

	private TimerSetType setType_;

	public const int SecondFieldNumber = 6;

	private int second_;

	public const int NodeIdFieldNumber = 14;

	private int nodeId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TreeOwnerId
	{
		get
		{
			return treeOwnerId_;
		}
		set
		{
			treeOwnerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TreeIncId
	{
		get
		{
			return treeIncId_;
		}
		set
		{
			treeIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TimerType
	{
		get
		{
			return timerType_;
		}
		set
		{
			timerType_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimerSetType SetType
	{
		get
		{
			return setType_;
		}
		set
		{
			setType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Second
	{
		get
		{
			return second_;
		}
		set
		{
			second_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NodeId
	{
		get
		{
			return nodeId_;
		}
		set
		{
			nodeId_ = value;
		}
	}

	public static BtSetTimerInfoRequest Create()
	{
		return new BtSetTimerInfoRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtSetTimerInfoRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtSetTimerInfoRequest(BtSetTimerInfoRequest other)
		: this()
	{
		treeOwnerId_ = other.treeOwnerId_;
		treeIncId_ = other.treeIncId_;
		timerType_ = other.timerType_;
		setType_ = other.setType_;
		second_ = other.second_;
		nodeId_ = other.nodeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtSetTimerInfoRequest Clone()
	{
		return new BtSetTimerInfoRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BtSetTimerInfoRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BtSetTimerInfoRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TreeOwnerId != other.TreeOwnerId)
		{
			return false;
		}
		if (TreeIncId != other.TreeIncId)
		{
			return false;
		}
		if (TimerType != other.TimerType)
		{
			return false;
		}
		if (SetType != other.SetType)
		{
			return false;
		}
		if (Second != other.Second)
		{
			return false;
		}
		if (NodeId != other.NodeId)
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
		if (TreeOwnerId != 0)
		{
			num ^= TreeOwnerId.GetHashCode();
		}
		if (TreeIncId != 0L)
		{
			num ^= TreeIncId.GetHashCode();
		}
		if (TimerType.Length != 0)
		{
			num ^= TimerType.GetHashCode();
		}
		if (SetType != TimerSetType.Add)
		{
			num ^= SetType.GetHashCode();
		}
		if (Second != 0)
		{
			num ^= Second.GetHashCode();
		}
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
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
		if (TreeOwnerId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TreeOwnerId);
		}
		if (Second != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Second);
		}
		if (TreeIncId != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(TreeIncId);
		}
		if (SetType != TimerSetType.Add)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)SetType);
		}
		if (TimerType.Length != 0)
		{
			output.WriteRawTag((byte)90);
			output.WriteString(TimerType);
		}
		if (NodeId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(NodeId);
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
		if (TreeOwnerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreeOwnerId);
		}
		if (TreeIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TreeIncId);
		}
		if (TimerType.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TimerType);
		}
		if (SetType != TimerSetType.Add)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SetType);
		}
		if (Second != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Second);
		}
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BtSetTimerInfoRequest other)
	{
		if (other != null)
		{
			if (other.TreeOwnerId != 0)
			{
				TreeOwnerId = other.TreeOwnerId;
			}
			if (other.TreeIncId != 0L)
			{
				TreeIncId = other.TreeIncId;
			}
			if (other.TimerType.Length != 0)
			{
				TimerType = other.TimerType;
			}
			if (other.SetType != TimerSetType.Add)
			{
				SetType = other.SetType;
			}
			if (other.Second != 0)
			{
				Second = other.Second;
			}
			if (other.NodeId != 0)
			{
				NodeId = other.NodeId;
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
				TreeOwnerId = input.ReadInt32();
				break;
			case 48u:
				Second = input.ReadInt32();
				break;
			case 56u:
				TreeIncId = input.ReadInt64();
				break;
			case 72u:
				SetType = (TimerSetType)input.ReadEnum();
				break;
			case 90u:
				TimerType = input.ReadString();
				break;
			case 112u:
				NodeId = input.ReadInt32();
				break;
			}
		}
	}
}
