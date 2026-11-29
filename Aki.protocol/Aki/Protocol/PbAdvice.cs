using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PbAdvice : IMessage<PbAdvice>, IMessage, IEquatable<PbAdvice>, IDeepCloneable<PbAdvice>, IBufferMessage
{
	private static readonly MessageParser<PbAdvice> _parser = new MessageParser<PbAdvice>((Func<PbAdvice>)(() => new PbAdvice()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private long id_;

	public const int AreaIdFieldNumber = 2;

	private int areaId_;

	public const int ContentsFieldNumber = 3;

	private static readonly FieldCodec<PbAdviceContent> _repeated_contents_codec = FieldCodec.ForMessage<PbAdviceContent>(26u, PbAdviceContent.Parser);

	private readonly RepeatedField<PbAdviceContent> contents_ = new RepeatedField<PbAdviceContent>();

	public const int UpVoteFieldNumber = 4;

	private int upVote_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PbAdvice> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Id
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
	public int AreaId
	{
		get
		{
			return areaId_;
		}
		set
		{
			areaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PbAdviceContent> Contents => contents_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UpVote
	{
		get
		{
			return upVote_;
		}
		set
		{
			upVote_ = value;
		}
	}

	public static PbAdvice Create()
	{
		return new PbAdvice();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbAdvice()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbAdvice(PbAdvice other)
		: this()
	{
		id_ = other.id_;
		areaId_ = other.areaId_;
		contents_ = other.contents_.Clone();
		upVote_ = other.upVote_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbAdvice Clone()
	{
		return new PbAdvice(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PbAdvice);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PbAdvice other)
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
		if (AreaId != other.AreaId)
		{
			return false;
		}
		if (!contents_.Equals(other.contents_))
		{
			return false;
		}
		if (UpVote != other.UpVote)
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
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (AreaId != 0)
		{
			num ^= AreaId.GetHashCode();
		}
		num ^= ((object)contents_).GetHashCode();
		if (UpVote != 0)
		{
			num ^= UpVote.GetHashCode();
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
		if (Id != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(Id);
		}
		if (AreaId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(AreaId);
		}
		contents_.WriteTo(ref output, _repeated_contents_codec);
		if (UpVote != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(UpVote);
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
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Id);
		}
		if (AreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AreaId);
		}
		num += contents_.CalculateSize(_repeated_contents_codec);
		if (UpVote != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UpVote);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PbAdvice other)
	{
		if (other != null)
		{
			if (other.Id != 0L)
			{
				Id = other.Id;
			}
			if (other.AreaId != 0)
			{
				AreaId = other.AreaId;
			}
			contents_.Add((IEnumerable<PbAdviceContent>)other.contents_);
			if (other.UpVote != 0)
			{
				UpVote = other.UpVote;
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
				Id = input.ReadInt64();
				break;
			case 16u:
				AreaId = input.ReadInt32();
				break;
			case 26u:
				contents_.AddEntriesFrom(ref input, _repeated_contents_codec);
				break;
			case 32u:
				UpVote = input.ReadInt32();
				break;
			}
		}
	}
}
