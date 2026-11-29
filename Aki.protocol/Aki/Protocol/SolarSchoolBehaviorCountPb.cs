using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolBehaviorCountPb : IMessage<SolarSchoolBehaviorCountPb>, IMessage, IEquatable<SolarSchoolBehaviorCountPb>, IDeepCloneable<SolarSchoolBehaviorCountPb>, IBufferMessage
{
	private static readonly MessageParser<SolarSchoolBehaviorCountPb> _parser = new MessageParser<SolarSchoolBehaviorCountPb>((Func<SolarSchoolBehaviorCountPb>)(() => new SolarSchoolBehaviorCountPb()));

	private UnknownFieldSet _unknownFields;

	public const int BehaviorIdFieldNumber = 1;

	private int behaviorId_;

	public const int TotalCountFieldNumber = 2;

	private int totalCount_;

	public const int SuccessCountFieldNumber = 3;

	private int successCount_;

	public const int SpecialStateFieldNumber = 4;

	private int specialState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SolarSchoolBehaviorCountPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BehaviorId
	{
		get
		{
			return behaviorId_;
		}
		set
		{
			behaviorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalCount
	{
		get
		{
			return totalCount_;
		}
		set
		{
			totalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuccessCount
	{
		get
		{
			return successCount_;
		}
		set
		{
			successCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpecialState
	{
		get
		{
			return specialState_;
		}
		set
		{
			specialState_ = value;
		}
	}

	public static SolarSchoolBehaviorCountPb Create()
	{
		return new SolarSchoolBehaviorCountPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolBehaviorCountPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolBehaviorCountPb(SolarSchoolBehaviorCountPb other)
		: this()
	{
		behaviorId_ = other.behaviorId_;
		totalCount_ = other.totalCount_;
		successCount_ = other.successCount_;
		specialState_ = other.specialState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolBehaviorCountPb Clone()
	{
		return new SolarSchoolBehaviorCountPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolBehaviorCountPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolBehaviorCountPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BehaviorId != other.BehaviorId)
		{
			return false;
		}
		if (TotalCount != other.TotalCount)
		{
			return false;
		}
		if (SuccessCount != other.SuccessCount)
		{
			return false;
		}
		if (SpecialState != other.SpecialState)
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
		if (BehaviorId != 0)
		{
			num ^= BehaviorId.GetHashCode();
		}
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
		}
		if (SuccessCount != 0)
		{
			num ^= SuccessCount.GetHashCode();
		}
		if (SpecialState != 0)
		{
			num ^= SpecialState.GetHashCode();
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
		if (BehaviorId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BehaviorId);
		}
		if (TotalCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TotalCount);
		}
		if (SuccessCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SuccessCount);
		}
		if (SpecialState != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(SpecialState);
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
		if (BehaviorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BehaviorId);
		}
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		if (SuccessCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuccessCount);
		}
		if (SpecialState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpecialState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolBehaviorCountPb other)
	{
		if (other != null)
		{
			if (other.BehaviorId != 0)
			{
				BehaviorId = other.BehaviorId;
			}
			if (other.TotalCount != 0)
			{
				TotalCount = other.TotalCount;
			}
			if (other.SuccessCount != 0)
			{
				SuccessCount = other.SuccessCount;
			}
			if (other.SpecialState != 0)
			{
				SpecialState = other.SpecialState;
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
				BehaviorId = input.ReadInt32();
				break;
			case 16u:
				TotalCount = input.ReadInt32();
				break;
			case 24u:
				SuccessCount = input.ReadInt32();
				break;
			case 32u:
				SpecialState = input.ReadInt32();
				break;
			}
		}
	}
}
