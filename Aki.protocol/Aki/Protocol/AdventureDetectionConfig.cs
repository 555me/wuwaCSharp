using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AdventureDetectionConfig : IMessage<AdventureDetectionConfig>, IMessage, IEquatable<AdventureDetectionConfig>, IDeepCloneable<AdventureDetectionConfig>, IBufferMessage
{
	private static readonly MessageParser<AdventureDetectionConfig> _parser = new MessageParser<AdventureDetectionConfig>((Func<AdventureDetectionConfig>)(() => new AdventureDetectionConfig()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int EffectBeginTimeFieldNumber = 2;

	private long effectBeginTime_;

	public const int EffectEndTimeFieldNumber = 3;

	private long effectEndTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AdventureDetectionConfig> Parser => _parser;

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
	public long EffectBeginTime
	{
		get
		{
			return effectBeginTime_;
		}
		set
		{
			effectBeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EffectEndTime
	{
		get
		{
			return effectEndTime_;
		}
		set
		{
			effectEndTime_ = value;
		}
	}

	public static AdventureDetectionConfig Create()
	{
		return new AdventureDetectionConfig();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdventureDetectionConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdventureDetectionConfig(AdventureDetectionConfig other)
		: this()
	{
		id_ = other.id_;
		effectBeginTime_ = other.effectBeginTime_;
		effectEndTime_ = other.effectEndTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdventureDetectionConfig Clone()
	{
		return new AdventureDetectionConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AdventureDetectionConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AdventureDetectionConfig other)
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
		if (EffectBeginTime != other.EffectBeginTime)
		{
			return false;
		}
		if (EffectEndTime != other.EffectEndTime)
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
		if (EffectBeginTime != 0L)
		{
			num ^= EffectBeginTime.GetHashCode();
		}
		if (EffectEndTime != 0L)
		{
			num ^= EffectEndTime.GetHashCode();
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
		if (EffectBeginTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(EffectBeginTime);
		}
		if (EffectEndTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(EffectEndTime);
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
		if (EffectBeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EffectBeginTime);
		}
		if (EffectEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EffectEndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AdventureDetectionConfig other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.EffectBeginTime != 0L)
			{
				EffectBeginTime = other.EffectBeginTime;
			}
			if (other.EffectEndTime != 0L)
			{
				EffectEndTime = other.EffectEndTime;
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
				EffectBeginTime = input.ReadInt64();
				break;
			case 24u:
				EffectEndTime = input.ReadInt64();
				break;
			}
		}
	}
}
