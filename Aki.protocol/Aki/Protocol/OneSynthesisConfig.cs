using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OneSynthesisConfig : IMessage<OneSynthesisConfig>, IMessage, IEquatable<OneSynthesisConfig>, IDeepCloneable<OneSynthesisConfig>, IBufferMessage
{
	private static readonly MessageParser<OneSynthesisConfig> _parser = new MessageParser<OneSynthesisConfig>((Func<OneSynthesisConfig>)(() => new OneSynthesisConfig()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int LimitBeginTimeFieldNumber = 2;

	private long limitBeginTime_;

	public const int LimitEndTimeFieldNumber = 3;

	private long limitEndTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OneSynthesisConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitBeginTime
	{
		get
		{
			return limitBeginTime_;
		}
		set
		{
			limitBeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitEndTime
	{
		get
		{
			return limitEndTime_;
		}
		set
		{
			limitEndTime_ = value;
		}
	}

	public static OneSynthesisConfig Create()
	{
		return new OneSynthesisConfig();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneSynthesisConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneSynthesisConfig(OneSynthesisConfig other)
		: this()
	{
		id_ = other.id_;
		limitBeginTime_ = other.limitBeginTime_;
		limitEndTime_ = other.limitEndTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneSynthesisConfig Clone()
	{
		return new OneSynthesisConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OneSynthesisConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OneSynthesisConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (LimitBeginTime != other.LimitBeginTime)
		{
			return false;
		}
		if (LimitEndTime != other.LimitEndTime)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (LimitBeginTime != 0L)
		{
			num ^= LimitBeginTime.GetHashCode();
		}
		if (LimitEndTime != 0L)
		{
			num ^= LimitEndTime.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (LimitBeginTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(LimitBeginTime);
		}
		if (LimitEndTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(LimitEndTime);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (LimitBeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitBeginTime);
		}
		if (LimitEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitEndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OneSynthesisConfig other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.LimitBeginTime != 0L)
			{
				LimitBeginTime = other.LimitBeginTime;
			}
			if (other.LimitEndTime != 0L)
			{
				LimitEndTime = other.LimitEndTime;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				LimitBeginTime = input.ReadInt64();
				break;
			case 24u:
				LimitEndTime = input.ReadInt64();
				break;
			}
		}
	}
}
