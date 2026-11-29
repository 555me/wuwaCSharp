using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryBagUpdateContext : IMessage<HonamiStoryBagUpdateContext>, IMessage, IEquatable<HonamiStoryBagUpdateContext>, IDeepCloneable<HonamiStoryBagUpdateContext>, IBufferMessage
{
	private static readonly MessageParser<HonamiStoryBagUpdateContext> _parser = new MessageParser<HonamiStoryBagUpdateContext>((Func<HonamiStoryBagUpdateContext>)(() => new HonamiStoryBagUpdateContext()));

	private UnknownFieldSet _unknownFields;

	public const int BackPackConfigIdFieldNumber = 1;

	private int backPackConfigId_;

	public const int HonamiStoryBagUpdateInfoFieldNumber = 2;

	private static readonly FieldCodec<HonamiStoryBagUpdateInfo> _repeated_honamiStoryBagUpdateInfo_codec = FieldCodec.ForMessage<HonamiStoryBagUpdateInfo>(18u, Aki.Protocol.HonamiStoryBagUpdateInfo.Parser);

	private readonly RepeatedField<HonamiStoryBagUpdateInfo> honamiStoryBagUpdateInfo_ = new RepeatedField<HonamiStoryBagUpdateInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HonamiStoryBagUpdateContext> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BackPackConfigId
	{
		get
		{
			return backPackConfigId_;
		}
		set
		{
			backPackConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HonamiStoryBagUpdateInfo> HonamiStoryBagUpdateInfo => honamiStoryBagUpdateInfo_;

	public static HonamiStoryBagUpdateContext Create()
	{
		return new HonamiStoryBagUpdateContext();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagUpdateContext()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagUpdateContext(HonamiStoryBagUpdateContext other)
		: this()
	{
		backPackConfigId_ = other.backPackConfigId_;
		honamiStoryBagUpdateInfo_ = other.honamiStoryBagUpdateInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagUpdateContext Clone()
	{
		return new HonamiStoryBagUpdateContext(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryBagUpdateContext);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryBagUpdateContext other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BackPackConfigId != other.BackPackConfigId)
		{
			return false;
		}
		if (!honamiStoryBagUpdateInfo_.Equals(other.honamiStoryBagUpdateInfo_))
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
		if (BackPackConfigId != 0)
		{
			num ^= BackPackConfigId.GetHashCode();
		}
		num ^= ((object)honamiStoryBagUpdateInfo_).GetHashCode();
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
		if (BackPackConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BackPackConfigId);
		}
		honamiStoryBagUpdateInfo_.WriteTo(ref output, _repeated_honamiStoryBagUpdateInfo_codec);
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
		if (BackPackConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BackPackConfigId);
		}
		num += honamiStoryBagUpdateInfo_.CalculateSize(_repeated_honamiStoryBagUpdateInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryBagUpdateContext other)
	{
		if (other != null)
		{
			if (other.BackPackConfigId != 0)
			{
				BackPackConfigId = other.BackPackConfigId;
			}
			honamiStoryBagUpdateInfo_.Add((IEnumerable<HonamiStoryBagUpdateInfo>)other.honamiStoryBagUpdateInfo_);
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
				BackPackConfigId = input.ReadInt32();
				break;
			case 18u:
				honamiStoryBagUpdateInfo_.AddEntriesFrom(ref input, _repeated_honamiStoryBagUpdateInfo_codec);
				break;
			}
		}
	}
}
