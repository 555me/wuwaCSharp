using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ChangeWeatherRequest)]
public sealed class ChangeWeatherRequest : IMessage<ChangeWeatherRequest>, IMessage, IEquatable<ChangeWeatherRequest>, IDeepCloneable<ChangeWeatherRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WeatherIdFieldNumber = 10;

	private int weatherId_;

	public const int ReasonFieldNumber = 1;

	private ChangeWeatherReason reason_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeatherId
	{
		get
		{
			return weatherId_;
		}
		set
		{
			weatherId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeWeatherReason Reason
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

	public static ChangeWeatherRequest Create()
	{
		return new ChangeWeatherRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeWeatherRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeWeatherRequest(ChangeWeatherRequest other)
		: this()
	{
		weatherId_ = other.weatherId_;
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeWeatherRequest Clone()
	{
		return new ChangeWeatherRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChangeWeatherRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChangeWeatherRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WeatherId != other.WeatherId)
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
		if (WeatherId != 0)
		{
			num ^= WeatherId.GetHashCode();
		}
		if (Reason != ChangeWeatherReason.ClientDefault)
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
		if (Reason != ChangeWeatherReason.ClientDefault)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Reason);
		}
		if (WeatherId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(WeatherId);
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
		if (WeatherId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeatherId);
		}
		if (Reason != ChangeWeatherReason.ClientDefault)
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
	public void MergeFrom(ChangeWeatherRequest other)
	{
		if (other != null)
		{
			if (other.WeatherId != 0)
			{
				WeatherId = other.WeatherId;
			}
			if (other.Reason != ChangeWeatherReason.ClientDefault)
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
			case 8u:
				Reason = (ChangeWeatherReason)input.ReadEnum();
				break;
			case 80u:
				WeatherId = input.ReadInt32();
				break;
			}
		}
	}
}
