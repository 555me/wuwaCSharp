using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorTaskPb : IMessage<MotorTaskPb>, IMessage, IEquatable<MotorTaskPb>, IDeepCloneable<MotorTaskPb>, IBufferMessage
{
	private static readonly MessageParser<MotorTaskPb> _parser = new MessageParser<MotorTaskPb>((Func<MotorTaskPb>)(() => new MotorTaskPb()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int TypeFieldNumber = 2;

	private MotorTaskTypePb type_;

	public const int ProcessFieldNumber = 3;

	private MotorTaskProcessPb process_;

	public const int RewardFieldNumber = 4;

	private MotorTaskRewardPb reward_;

	public const int EndTimeFieldNumber = 5;

	private long endTime_;

	public const int StartTimeFieldNumber = 6;

	private long startTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotorTaskPb> Parser => _parser;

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
	public MotorTaskTypePb Type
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
	public MotorTaskProcessPb Process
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
	public MotorTaskRewardPb Reward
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long StartTime
	{
		get
		{
			return startTime_;
		}
		set
		{
			startTime_ = value;
		}
	}

	public static MotorTaskPb Create()
	{
		return new MotorTaskPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorTaskPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorTaskPb(MotorTaskPb other)
		: this()
	{
		id_ = other.id_;
		type_ = other.type_;
		process_ = ((other.process_ != null) ? other.process_.Clone() : null);
		reward_ = ((other.reward_ != null) ? other.reward_.Clone() : null);
		endTime_ = other.endTime_;
		startTime_ = other.startTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorTaskPb Clone()
	{
		return new MotorTaskPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorTaskPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorTaskPb other)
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
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (StartTime != other.StartTime)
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
		if (Type != MotorTaskTypePb.Unknown)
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
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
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
		if (Type != MotorTaskTypePb.Unknown)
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
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(EndTime);
		}
		if (StartTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(StartTime);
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
		if (Type != MotorTaskTypePb.Unknown)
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
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorTaskPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.Type != MotorTaskTypePb.Unknown)
		{
			Type = other.Type;
		}
		if (other.process_ != null)
		{
			if (process_ == null)
			{
				Process = new MotorTaskProcessPb();
			}
			Process.MergeFrom(other.Process);
		}
		if (other.reward_ != null)
		{
			if (reward_ == null)
			{
				Reward = new MotorTaskRewardPb();
			}
			Reward.MergeFrom(other.Reward);
		}
		if (other.EndTime != 0L)
		{
			EndTime = other.EndTime;
		}
		if (other.StartTime != 0L)
		{
			StartTime = other.StartTime;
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
				Type = (MotorTaskTypePb)input.ReadEnum();
				break;
			case 26u:
				if (process_ == null)
				{
					Process = new MotorTaskProcessPb();
				}
				input.ReadMessage((IMessage)(object)Process);
				break;
			case 34u:
				if (reward_ == null)
				{
					Reward = new MotorTaskRewardPb();
				}
				input.ReadMessage((IMessage)(object)Reward);
				break;
			case 40u:
				EndTime = input.ReadInt64();
				break;
			case 48u:
				StartTime = input.ReadInt64();
				break;
			}
		}
	}
}
