using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HarvestLevelReward : IMessage<HarvestLevelReward>, IMessage, IEquatable<HarvestLevelReward>, IDeepCloneable<HarvestLevelReward>, IBufferMessage
{
	private static readonly MessageParser<HarvestLevelReward> _parser = new MessageParser<HarvestLevelReward>((Func<HarvestLevelReward>)(() => new HarvestLevelReward()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int StartTimeFieldNumber = 2;

	private int startTime_;

	public const int IsOpenFieldNumber = 3;

	private bool isOpen_;

	public const int PointFieldNumber = 4;

	private int point_;

	public const int DiffFieldNumber = 5;

	private int diff_;

	public const int StateFieldNumber = 6;

	private SignState state_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HarvestLevelReward> Parser => _parser;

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
	public int StartTime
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsOpen
	{
		get
		{
			return isOpen_;
		}
		set
		{
			isOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Point
	{
		get
		{
			return point_;
		}
		set
		{
			point_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Diff
	{
		get
		{
			return diff_;
		}
		set
		{
			diff_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SignState State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	public static HarvestLevelReward Create()
	{
		return new HarvestLevelReward();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HarvestLevelReward()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HarvestLevelReward(HarvestLevelReward other)
		: this()
	{
		id_ = other.id_;
		startTime_ = other.startTime_;
		isOpen_ = other.isOpen_;
		point_ = other.point_;
		diff_ = other.diff_;
		state_ = other.state_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HarvestLevelReward Clone()
	{
		return new HarvestLevelReward(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HarvestLevelReward);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HarvestLevelReward other)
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
		if (StartTime != other.StartTime)
		{
			return false;
		}
		if (IsOpen != other.IsOpen)
		{
			return false;
		}
		if (Point != other.Point)
		{
			return false;
		}
		if (Diff != other.Diff)
		{
			return false;
		}
		if (State != other.State)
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
		if (StartTime != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (IsOpen)
		{
			num ^= IsOpen.GetHashCode();
		}
		if (Point != 0)
		{
			num ^= Point.GetHashCode();
		}
		if (Diff != 0)
		{
			num ^= Diff.GetHashCode();
		}
		if (State != SignState.Lock)
		{
			num ^= State.GetHashCode();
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
		if (StartTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(StartTime);
		}
		if (IsOpen)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsOpen);
		}
		if (Point != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Point);
		}
		if (Diff != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Diff);
		}
		if (State != SignState.Lock)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)State);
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
		if (StartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartTime);
		}
		if (IsOpen)
		{
			num += 2;
		}
		if (Point != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Point);
		}
		if (Diff != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Diff);
		}
		if (State != SignState.Lock)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HarvestLevelReward other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.StartTime != 0)
			{
				StartTime = other.StartTime;
			}
			if (other.IsOpen)
			{
				IsOpen = other.IsOpen;
			}
			if (other.Point != 0)
			{
				Point = other.Point;
			}
			if (other.Diff != 0)
			{
				Diff = other.Diff;
			}
			if (other.State != SignState.Lock)
			{
				State = other.State;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				StartTime = input.ReadInt32();
				break;
			case 24u:
				IsOpen = input.ReadBool();
				break;
			case 32u:
				Point = input.ReadInt32();
				break;
			case 40u:
				Diff = input.ReadInt32();
				break;
			case 48u:
				State = (SignState)input.ReadEnum();
				break;
			}
		}
	}
}
