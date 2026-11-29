using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PreOpenDetections : IMessage<PreOpenDetections>, IMessage, IEquatable<PreOpenDetections>, IDeepCloneable<PreOpenDetections>, IBufferMessage
{
	private static readonly MessageParser<PreOpenDetections> _parser = new MessageParser<PreOpenDetections>((Func<PreOpenDetections>)(() => new PreOpenDetections()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int PreOpenIdFieldNumber = 2;

	private int preOpenId_;

	public const int PreOpenBeginTimeFieldNumber = 3;

	private long preOpenBeginTime_;

	public const int PreOpenEndTimeFieldNumber = 4;

	private long preOpenEndTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PreOpenDetections> Parser => _parser;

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
	public int PreOpenId
	{
		get
		{
			return preOpenId_;
		}
		set
		{
			preOpenId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PreOpenBeginTime
	{
		get
		{
			return preOpenBeginTime_;
		}
		set
		{
			preOpenBeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PreOpenEndTime
	{
		get
		{
			return preOpenEndTime_;
		}
		set
		{
			preOpenEndTime_ = value;
		}
	}

	public static PreOpenDetections Create()
	{
		return new PreOpenDetections();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreOpenDetections()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreOpenDetections(PreOpenDetections other)
		: this()
	{
		id_ = other.id_;
		preOpenId_ = other.preOpenId_;
		preOpenBeginTime_ = other.preOpenBeginTime_;
		preOpenEndTime_ = other.preOpenEndTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreOpenDetections Clone()
	{
		return new PreOpenDetections(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PreOpenDetections);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PreOpenDetections other)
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
		if (PreOpenId != other.PreOpenId)
		{
			return false;
		}
		if (PreOpenBeginTime != other.PreOpenBeginTime)
		{
			return false;
		}
		if (PreOpenEndTime != other.PreOpenEndTime)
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
		if (PreOpenId != 0)
		{
			num ^= PreOpenId.GetHashCode();
		}
		if (PreOpenBeginTime != 0L)
		{
			num ^= PreOpenBeginTime.GetHashCode();
		}
		if (PreOpenEndTime != 0L)
		{
			num ^= PreOpenEndTime.GetHashCode();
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
		if (PreOpenId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PreOpenId);
		}
		if (PreOpenBeginTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(PreOpenBeginTime);
		}
		if (PreOpenEndTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(PreOpenEndTime);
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
		if (PreOpenId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreOpenId);
		}
		if (PreOpenBeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PreOpenBeginTime);
		}
		if (PreOpenEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PreOpenEndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PreOpenDetections other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.PreOpenId != 0)
			{
				PreOpenId = other.PreOpenId;
			}
			if (other.PreOpenBeginTime != 0L)
			{
				PreOpenBeginTime = other.PreOpenBeginTime;
			}
			if (other.PreOpenEndTime != 0L)
			{
				PreOpenEndTime = other.PreOpenEndTime;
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
				PreOpenId = input.ReadInt32();
				break;
			case 24u:
				PreOpenBeginTime = input.ReadInt64();
				break;
			case 32u:
				PreOpenEndTime = input.ReadInt64();
				break;
			}
		}
	}
}
