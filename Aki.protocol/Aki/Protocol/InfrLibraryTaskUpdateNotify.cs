using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InfrLibraryTaskUpdateNotify)]
public sealed class InfrLibraryTaskUpdateNotify : IMessage<InfrLibraryTaskUpdateNotify>, IMessage, IEquatable<InfrLibraryTaskUpdateNotify>, IDeepCloneable<InfrLibraryTaskUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ArchiveTasksFieldNumber = 10;

	private static readonly FieldCodec<InfrTaskPb> _repeated_archiveTasks_codec = FieldCodec.ForMessage<InfrTaskPb>(82u, InfrTaskPb.Parser);

	private readonly RepeatedField<InfrTaskPb> archiveTasks_ = new RepeatedField<InfrTaskPb>();

	public const int PhoneTasksFieldNumber = 14;

	private static readonly FieldCodec<InfrTaskPb> _repeated_phoneTasks_codec = FieldCodec.ForMessage<InfrTaskPb>(114u, InfrTaskPb.Parser);

	private readonly RepeatedField<InfrTaskPb> phoneTasks_ = new RepeatedField<InfrTaskPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<InfrTaskPb> ArchiveTasks => archiveTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<InfrTaskPb> PhoneTasks => phoneTasks_;

	public static InfrLibraryTaskUpdateNotify Create()
	{
		return new InfrLibraryTaskUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrLibraryTaskUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrLibraryTaskUpdateNotify(InfrLibraryTaskUpdateNotify other)
		: this()
	{
		archiveTasks_ = other.archiveTasks_.Clone();
		phoneTasks_ = other.phoneTasks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrLibraryTaskUpdateNotify Clone()
	{
		return new InfrLibraryTaskUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InfrLibraryTaskUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InfrLibraryTaskUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!archiveTasks_.Equals(other.archiveTasks_))
		{
			return false;
		}
		if (!phoneTasks_.Equals(other.phoneTasks_))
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
		num ^= ((object)archiveTasks_).GetHashCode();
		num ^= ((object)phoneTasks_).GetHashCode();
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
		archiveTasks_.WriteTo(ref output, _repeated_archiveTasks_codec);
		phoneTasks_.WriteTo(ref output, _repeated_phoneTasks_codec);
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
		num += archiveTasks_.CalculateSize(_repeated_archiveTasks_codec);
		num += phoneTasks_.CalculateSize(_repeated_phoneTasks_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InfrLibraryTaskUpdateNotify other)
	{
		if (other != null)
		{
			archiveTasks_.Add((IEnumerable<InfrTaskPb>)other.archiveTasks_);
			phoneTasks_.Add((IEnumerable<InfrTaskPb>)other.phoneTasks_);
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
			case 82u:
				archiveTasks_.AddEntriesFrom(ref input, _repeated_archiveTasks_codec);
				break;
			case 114u:
				phoneTasks_.AddEntriesFrom(ref input, _repeated_phoneTasks_codec);
				break;
			}
		}
	}
}
