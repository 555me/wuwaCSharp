using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ActivityBpInfo : IMessage<ActivityBpInfo>, IMessage, IEquatable<ActivityBpInfo>, IDeepCloneable<ActivityBpInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int BpLevelFieldNumber = 2;

	private int bpLevel_;

	public const int BpExpFieldNumber = 3;

	private long bpExp_;

	public const int NextNeedExpFieldNumber = 4;

	private long nextNeedExp_;

	public const int CommonTakeFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_commonTake_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> commonTake_ = new RepeatedField<int>();

	public const int LimitTakeFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_limitTake_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> limitTake_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BpLevel
	{
		get
		{
			return bpLevel_;
		}
		set
		{
			bpLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BpExp
	{
		get
		{
			return bpExp_;
		}
		set
		{
			bpExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NextNeedExp
	{
		get
		{
			return nextNeedExp_;
		}
		set
		{
			nextNeedExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CommonTake => commonTake_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LimitTake => limitTake_;

	public static ActivityBpInfo Create()
	{
		return new ActivityBpInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityBpInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityBpInfo(ActivityBpInfo other)
		: this()
	{
		activityId_ = other.activityId_;
		bpLevel_ = other.bpLevel_;
		bpExp_ = other.bpExp_;
		nextNeedExp_ = other.nextNeedExp_;
		commonTake_ = other.commonTake_.Clone();
		limitTake_ = other.limitTake_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityBpInfo Clone()
	{
		return new ActivityBpInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityBpInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ActivityBpInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (BpLevel != other.BpLevel)
		{
			return false;
		}
		if (BpExp != other.BpExp)
		{
			return false;
		}
		if (NextNeedExp != other.NextNeedExp)
		{
			return false;
		}
		if (!commonTake_.Equals(other.commonTake_))
		{
			return false;
		}
		if (!limitTake_.Equals(other.limitTake_))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (BpLevel != 0)
		{
			num ^= BpLevel.GetHashCode();
		}
		if (BpExp != 0L)
		{
			num ^= BpExp.GetHashCode();
		}
		if (NextNeedExp != 0L)
		{
			num ^= NextNeedExp.GetHashCode();
		}
		num ^= ((object)commonTake_).GetHashCode();
		num ^= ((object)limitTake_).GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ActivityId);
		}
		if (BpLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(BpLevel);
		}
		if (BpExp != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(BpExp);
		}
		if (NextNeedExp != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(NextNeedExp);
		}
		commonTake_.WriteTo(ref output, _repeated_commonTake_codec);
		limitTake_.WriteTo(ref output, _repeated_limitTake_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (BpLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BpLevel);
		}
		if (BpExp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BpExp);
		}
		if (NextNeedExp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextNeedExp);
		}
		num += commonTake_.CalculateSize(_repeated_commonTake_codec);
		num += limitTake_.CalculateSize(_repeated_limitTake_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ActivityBpInfo other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.BpLevel != 0)
			{
				BpLevel = other.BpLevel;
			}
			if (other.BpExp != 0L)
			{
				BpExp = other.BpExp;
			}
			if (other.NextNeedExp != 0L)
			{
				NextNeedExp = other.NextNeedExp;
			}
			commonTake_.Add((IEnumerable<int>)other.commonTake_);
			limitTake_.Add((IEnumerable<int>)other.limitTake_);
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
				ActivityId = input.ReadInt32();
				break;
			case 16u:
				BpLevel = input.ReadInt32();
				break;
			case 24u:
				BpExp = input.ReadInt64();
				break;
			case 32u:
				NextNeedExp = input.ReadInt64();
				break;
			case 40u:
			case 42u:
				commonTake_.AddEntriesFrom(ref input, _repeated_commonTake_codec);
				break;
			case 48u:
			case 50u:
				limitTake_.AddEntriesFrom(ref input, _repeated_limitTake_codec);
				break;
			}
		}
	}
}
