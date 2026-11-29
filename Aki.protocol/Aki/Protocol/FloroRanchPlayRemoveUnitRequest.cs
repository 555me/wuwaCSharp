using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FloroRanchPlayRemoveUnitRequest)]
public sealed class FloroRanchPlayRemoveUnitRequest : IMessage<FloroRanchPlayRemoveUnitRequest>, IMessage, IEquatable<FloroRanchPlayRemoveUnitRequest>, IDeepCloneable<FloroRanchPlayRemoveUnitRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 7;

	private int activityId_;

	public const int SubInsIdFieldNumber = 6;

	private int subInsId_;

	public const int UnitIncIdFieldNumber = 10;

	private int unitIncId_;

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
	public int SubInsId
	{
		get
		{
			return subInsId_;
		}
		set
		{
			subInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnitIncId
	{
		get
		{
			return unitIncId_;
		}
		set
		{
			unitIncId_ = value;
		}
	}

	public static FloroRanchPlayRemoveUnitRequest Create()
	{
		return new FloroRanchPlayRemoveUnitRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayRemoveUnitRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayRemoveUnitRequest(FloroRanchPlayRemoveUnitRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		subInsId_ = other.subInsId_;
		unitIncId_ = other.unitIncId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayRemoveUnitRequest Clone()
	{
		return new FloroRanchPlayRemoveUnitRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchPlayRemoveUnitRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlayRemoveUnitRequest other)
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
		if (SubInsId != other.SubInsId)
		{
			return false;
		}
		if (UnitIncId != other.UnitIncId)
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
		if (SubInsId != 0)
		{
			num ^= SubInsId.GetHashCode();
		}
		if (UnitIncId != 0)
		{
			num ^= UnitIncId.GetHashCode();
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
		if (SubInsId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(SubInsId);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ActivityId);
		}
		if (UnitIncId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(UnitIncId);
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
		if (SubInsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubInsId);
		}
		if (UnitIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnitIncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchPlayRemoveUnitRequest other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.SubInsId != 0)
			{
				SubInsId = other.SubInsId;
			}
			if (other.UnitIncId != 0)
			{
				UnitIncId = other.UnitIncId;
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
			case 48u:
				SubInsId = input.ReadInt32();
				break;
			case 56u:
				ActivityId = input.ReadInt32();
				break;
			case 80u:
				UnitIncId = input.ReadInt32();
				break;
			}
		}
	}
}
