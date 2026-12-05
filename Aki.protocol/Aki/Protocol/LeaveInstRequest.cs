using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LeaveInstRequest)]
public sealed class LeaveInstRequest : IMessage<LeaveInstRequest>, IMessage, IEquatable<LeaveInstRequest>, IDeepCloneable<LeaveInstRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PosEntityIdFieldNumber = 4;

	private int posEntityId_;

	public const int WayFieldNumber = 15;

	private LeaveInstWay way_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PosEntityId
	{
		get
		{
			return posEntityId_;
		}
		set
		{
			posEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaveInstWay Way
	{
		get
		{
			return way_;
		}
		set
		{
			way_ = value;
		}
	}

	public static LeaveInstRequest Create()
	{
		return new LeaveInstRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaveInstRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaveInstRequest(LeaveInstRequest other)
		: this()
	{
		posEntityId_ = other.posEntityId_;
		way_ = other.way_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaveInstRequest Clone()
	{
		return new LeaveInstRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LeaveInstRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LeaveInstRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PosEntityId != other.PosEntityId)
		{
			return false;
		}
		if (Way != other.Way)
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
		if (PosEntityId != 0)
		{
			num ^= PosEntityId.GetHashCode();
		}
		if (Way != LeaveInstWay.Default)
		{
			num ^= Way.GetHashCode();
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
		if (PosEntityId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(PosEntityId);
		}
		if (Way != LeaveInstWay.Default)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)Way);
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
		if (PosEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PosEntityId);
		}
		if (Way != LeaveInstWay.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Way);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LeaveInstRequest other)
	{
		if (other != null)
		{
			if (other.PosEntityId != 0)
			{
				PosEntityId = other.PosEntityId;
			}
			if (other.Way != LeaveInstWay.Default)
			{
				Way = other.Way;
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
			case 32u:
				PosEntityId = input.ReadInt32();
				break;
			case 120u:
				Way = (LeaveInstWay)input.ReadEnum();
				break;
			}
		}
	}
}
