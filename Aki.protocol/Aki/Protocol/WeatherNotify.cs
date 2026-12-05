using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WeatherNotify)]
public sealed class WeatherNotify : IMessage<WeatherNotify>, IMessage, IEquatable<WeatherNotify>, IDeepCloneable<WeatherNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WeatherIdFieldNumber = 9;

	private int weatherId_;

	public const int IsClientFieldNumber = 13;

	private bool isClient_;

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
	public bool IsClient
	{
		get
		{
			return isClient_;
		}
		set
		{
			isClient_ = value;
		}
	}

	public static WeatherNotify Create()
	{
		return new WeatherNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeatherNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeatherNotify(WeatherNotify other)
		: this()
	{
		weatherId_ = other.weatherId_;
		isClient_ = other.isClient_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeatherNotify Clone()
	{
		return new WeatherNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeatherNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeatherNotify other)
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
		if (IsClient != other.IsClient)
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
		if (IsClient)
		{
			num ^= IsClient.GetHashCode();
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
		if (WeatherId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(WeatherId);
		}
		if (IsClient)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(IsClient);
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
		if (IsClient)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WeatherNotify other)
	{
		if (other != null)
		{
			if (other.WeatherId != 0)
			{
				WeatherId = other.WeatherId;
			}
			if (other.IsClient)
			{
				IsClient = other.IsClient;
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
			case 72u:
				WeatherId = input.ReadInt32();
				break;
			case 104u:
				IsClient = input.ReadBool();
				break;
			}
		}
	}
}
