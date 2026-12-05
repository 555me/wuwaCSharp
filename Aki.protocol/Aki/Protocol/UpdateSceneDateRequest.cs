using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UpdateSceneDateRequest)]
public sealed class UpdateSceneDateRequest : IMessage<UpdateSceneDateRequest>, IMessage, IEquatable<UpdateSceneDateRequest>, IDeepCloneable<UpdateSceneDateRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AddDaysFieldNumber = 4;

	private uint addDays_;

	public const int HourFieldNumber = 3;

	private int hour_;

	public const int MinuteFieldNumber = 9;

	private int minute_;

	public const int ReasonFieldNumber = 15;

	private SceneDateUpdateReason reason_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AddDays
	{
		get
		{
			return addDays_;
		}
		set
		{
			addDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Hour
	{
		get
		{
			return hour_;
		}
		set
		{
			hour_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Minute
	{
		get
		{
			return minute_;
		}
		set
		{
			minute_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneDateUpdateReason Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	public static UpdateSceneDateRequest Create()
	{
		return new UpdateSceneDateRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateSceneDateRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateSceneDateRequest(UpdateSceneDateRequest other)
		: this()
	{
		addDays_ = other.addDays_;
		hour_ = other.hour_;
		minute_ = other.minute_;
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateSceneDateRequest Clone()
	{
		return new UpdateSceneDateRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UpdateSceneDateRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UpdateSceneDateRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AddDays != other.AddDays)
		{
			return false;
		}
		if (Hour != other.Hour)
		{
			return false;
		}
		if (Minute != other.Minute)
		{
			return false;
		}
		if (Reason != other.Reason)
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
		if (AddDays != 0)
		{
			num ^= AddDays.GetHashCode();
		}
		if (Hour != 0)
		{
			num ^= Hour.GetHashCode();
		}
		if (Minute != 0)
		{
			num ^= Minute.GetHashCode();
		}
		if (Reason != SceneDateUpdateReason.TimeFlowAuto)
		{
			num ^= Reason.GetHashCode();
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
		if (Hour != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Hour);
		}
		if (AddDays != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteUInt32(AddDays);
		}
		if (Minute != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(Minute);
		}
		if (Reason != SceneDateUpdateReason.TimeFlowAuto)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)Reason);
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
		if (AddDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AddDays);
		}
		if (Hour != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Hour);
		}
		if (Minute != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Minute);
		}
		if (Reason != SceneDateUpdateReason.TimeFlowAuto)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UpdateSceneDateRequest other)
	{
		if (other != null)
		{
			if (other.AddDays != 0)
			{
				AddDays = other.AddDays;
			}
			if (other.Hour != 0)
			{
				Hour = other.Hour;
			}
			if (other.Minute != 0)
			{
				Minute = other.Minute;
			}
			if (other.Reason != SceneDateUpdateReason.TimeFlowAuto)
			{
				Reason = other.Reason;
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
				Hour = input.ReadInt32();
				break;
			case 32u:
				AddDays = input.ReadUInt32();
				break;
			case 72u:
				Minute = input.ReadInt32();
				break;
			case 120u:
				Reason = (SceneDateUpdateReason)input.ReadEnum();
				break;
			}
		}
	}
}
