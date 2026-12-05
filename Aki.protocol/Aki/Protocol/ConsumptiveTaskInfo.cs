using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ConsumptiveTaskInfo : IMessage<ConsumptiveTaskInfo>, IMessage, IEquatable<ConsumptiveTaskInfo>, IDeepCloneable<ConsumptiveTaskInfo>, IBufferMessage
{
	private static readonly MessageParser<ConsumptiveTaskInfo> _parser = new MessageParser<ConsumptiveTaskInfo>((Func<ConsumptiveTaskInfo>)(() => new ConsumptiveTaskInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int TypeFieldNumber = 2;

	private ConsumptiveTaskType type_;

	public const int ProcessFieldNumber = 3;

	private ConsumptiveTaskProcess process_;

	public const int RewardFieldNumber = 4;

	private ConsumptiveTaskReward reward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConsumptiveTaskInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveTaskType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveTaskProcess Process
	{
		get
		{
			return process_;
		}
		set
		{
			process_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveTaskReward Reward
	{
		get
		{
			return reward_;
		}
		set
		{
			reward_ = value;
		}
	}

	public static ConsumptiveTaskInfo Create()
	{
		return new ConsumptiveTaskInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveTaskInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveTaskInfo(ConsumptiveTaskInfo other)
		: this()
	{
		id_ = other.id_;
		type_ = other.type_;
		process_ = ((other.process_ != null) ? other.process_.Clone() : null);
		reward_ = ((other.reward_ != null) ? other.reward_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveTaskInfo Clone()
	{
		return new ConsumptiveTaskInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConsumptiveTaskInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConsumptiveTaskInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (!object.Equals(Process, other.Process))
		{
			return false;
		}
		if (!object.Equals(Reward, other.Reward))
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Type != ConsumptiveTaskType.Unknown)
		{
			num ^= Type.GetHashCode();
		}
		if (process_ != null)
		{
			num ^= Process.GetHashCode();
		}
		if (reward_ != null)
		{
			num ^= Reward.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (Type != ConsumptiveTaskType.Unknown)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
		}
		if (process_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Process);
		}
		if (reward_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Reward);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Type != ConsumptiveTaskType.Unknown)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (process_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Process);
		}
		if (reward_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Reward);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConsumptiveTaskInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.Type != ConsumptiveTaskType.Unknown)
		{
			Type = other.Type;
		}
		if (other.process_ != null)
		{
			if (process_ == null)
			{
				Process = new ConsumptiveTaskProcess();
			}
			Process.MergeFrom(other.Process);
		}
		if (other.reward_ != null)
		{
			if (reward_ == null)
			{
				Reward = new ConsumptiveTaskReward();
			}
			Reward.MergeFrom(other.Reward);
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
				Id = input.ReadInt32();
				break;
			case 16u:
				Type = (ConsumptiveTaskType)input.ReadEnum();
				break;
			case 26u:
				if (process_ == null)
				{
					Process = new ConsumptiveTaskProcess();
				}
				input.ReadMessage((IMessage)(object)Process);
				break;
			case 34u:
				if (reward_ == null)
				{
					Reward = new ConsumptiveTaskReward();
				}
				input.ReadMessage((IMessage)(object)Reward);
				break;
			}
		}
	}
}
