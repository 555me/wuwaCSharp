using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleQuestPointStateResponse)]
public sealed class RoleQuestPointStateResponse : IMessage<RoleQuestPointStateResponse>, IMessage, IEquatable<RoleQuestPointStateResponse>, IDeepCloneable<RoleQuestPointStateResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurrPointFieldNumber = 4;

	private int currPoint_;

	public const int MaxPointFieldNumber = 5;

	private int maxPoint_;

	public const int LastAddPointTimeFieldNumber = 13;

	private long lastAddPointTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrPoint
	{
		get
		{
			return currPoint_;
		}
		set
		{
			currPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxPoint
	{
		get
		{
			return maxPoint_;
		}
		set
		{
			maxPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LastAddPointTime
	{
		get
		{
			return lastAddPointTime_;
		}
		set
		{
			lastAddPointTime_ = value;
		}
	}

	public static RoleQuestPointStateResponse Create()
	{
		return new RoleQuestPointStateResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleQuestPointStateResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleQuestPointStateResponse(RoleQuestPointStateResponse other)
		: this()
	{
		currPoint_ = other.currPoint_;
		maxPoint_ = other.maxPoint_;
		lastAddPointTime_ = other.lastAddPointTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleQuestPointStateResponse Clone()
	{
		return new RoleQuestPointStateResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleQuestPointStateResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleQuestPointStateResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurrPoint != other.CurrPoint)
		{
			return false;
		}
		if (MaxPoint != other.MaxPoint)
		{
			return false;
		}
		if (LastAddPointTime != other.LastAddPointTime)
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
		if (CurrPoint != 0)
		{
			num ^= CurrPoint.GetHashCode();
		}
		if (MaxPoint != 0)
		{
			num ^= MaxPoint.GetHashCode();
		}
		if (LastAddPointTime != 0L)
		{
			num ^= LastAddPointTime.GetHashCode();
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
		if (CurrPoint != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CurrPoint);
		}
		if (MaxPoint != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(MaxPoint);
		}
		if (LastAddPointTime != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(LastAddPointTime);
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
		if (CurrPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrPoint);
		}
		if (MaxPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxPoint);
		}
		if (LastAddPointTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastAddPointTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleQuestPointStateResponse other)
	{
		if (other != null)
		{
			if (other.CurrPoint != 0)
			{
				CurrPoint = other.CurrPoint;
			}
			if (other.MaxPoint != 0)
			{
				MaxPoint = other.MaxPoint;
			}
			if (other.LastAddPointTime != 0L)
			{
				LastAddPointTime = other.LastAddPointTime;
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
				CurrPoint = input.ReadInt32();
				break;
			case 40u:
				MaxPoint = input.ReadInt32();
				break;
			case 104u:
				LastAddPointTime = input.ReadInt64();
				break;
			}
		}
	}
}
