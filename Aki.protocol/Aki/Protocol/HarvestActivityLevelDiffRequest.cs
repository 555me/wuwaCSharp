using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HarvestActivityLevelDiffRequest)]
public sealed class HarvestActivityLevelDiffRequest : IMessage<HarvestActivityLevelDiffRequest>, IMessage, IEquatable<HarvestActivityLevelDiffRequest>, IDeepCloneable<HarvestActivityLevelDiffRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 3;

	private int activityId_;

	public const int InstIdFieldNumber = 14;

	private int instId_;

	public const int DiffFieldNumber = 15;

	private int diff_;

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
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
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

	public static HarvestActivityLevelDiffRequest Create()
	{
		return new HarvestActivityLevelDiffRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HarvestActivityLevelDiffRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HarvestActivityLevelDiffRequest(HarvestActivityLevelDiffRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		instId_ = other.instId_;
		diff_ = other.diff_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HarvestActivityLevelDiffRequest Clone()
	{
		return new HarvestActivityLevelDiffRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HarvestActivityLevelDiffRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HarvestActivityLevelDiffRequest other)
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
		if (InstId != other.InstId)
		{
			return false;
		}
		if (Diff != other.Diff)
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (Diff != 0)
		{
			num ^= Diff.GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ActivityId);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(InstId);
		}
		if (Diff != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(Diff);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (Diff != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Diff);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HarvestActivityLevelDiffRequest other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.Diff != 0)
			{
				Diff = other.Diff;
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
			case 24u:
				ActivityId = input.ReadInt32();
				break;
			case 112u:
				InstId = input.ReadInt32();
				break;
			case 120u:
				Diff = input.ReadInt32();
				break;
			}
		}
	}
}
