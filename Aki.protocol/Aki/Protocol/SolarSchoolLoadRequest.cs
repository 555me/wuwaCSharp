using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SolarSchoolLoadRequest)]
public sealed class SolarSchoolLoadRequest : IMessage<SolarSchoolLoadRequest>, IMessage, IEquatable<SolarSchoolLoadRequest>, IDeepCloneable<SolarSchoolLoadRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 5;

	private int activityId_;

	public const int SlotIdFieldNumber = 7;

	private int slotId_;

	public const int SolarSchoolClientResVersionFieldNumber = 1;

	private int solarSchoolClientResVersion_;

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
	public int SlotId
	{
		get
		{
			return slotId_;
		}
		set
		{
			slotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SolarSchoolClientResVersion
	{
		get
		{
			return solarSchoolClientResVersion_;
		}
		set
		{
			solarSchoolClientResVersion_ = value;
		}
	}

	public static SolarSchoolLoadRequest Create()
	{
		return new SolarSchoolLoadRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolLoadRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolLoadRequest(SolarSchoolLoadRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		slotId_ = other.slotId_;
		solarSchoolClientResVersion_ = other.solarSchoolClientResVersion_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolLoadRequest Clone()
	{
		return new SolarSchoolLoadRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolLoadRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolLoadRequest other)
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
		if (SlotId != other.SlotId)
		{
			return false;
		}
		if (SolarSchoolClientResVersion != other.SolarSchoolClientResVersion)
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
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (SolarSchoolClientResVersion != 0)
		{
			num ^= SolarSchoolClientResVersion.GetHashCode();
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
		if (SolarSchoolClientResVersion != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SolarSchoolClientResVersion);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ActivityId);
		}
		if (SlotId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(SlotId);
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
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (SolarSchoolClientResVersion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SolarSchoolClientResVersion);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolLoadRequest other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.SlotId != 0)
			{
				SlotId = other.SlotId;
			}
			if (other.SolarSchoolClientResVersion != 0)
			{
				SolarSchoolClientResVersion = other.SolarSchoolClientResVersion;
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
				SolarSchoolClientResVersion = input.ReadInt32();
				break;
			case 40u:
				ActivityId = input.ReadInt32();
				break;
			case 56u:
				SlotId = input.ReadInt32();
				break;
			}
		}
	}
}
