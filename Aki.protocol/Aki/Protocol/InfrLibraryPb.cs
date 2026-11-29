using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InfrLibraryPb : IMessage<InfrLibraryPb>, IMessage, IEquatable<InfrLibraryPb>, IDeepCloneable<InfrLibraryPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ArchiveTasksFieldNumber = 1;

	private static readonly FieldCodec<InfrTaskPb> _repeated_archiveTasks_codec = FieldCodec.ForMessage<InfrTaskPb>(10u, InfrTaskPb.Parser);

	private readonly RepeatedField<InfrTaskPb> archiveTasks_ = new RepeatedField<InfrTaskPb>();

	public const int PhoneTasksFieldNumber = 2;

	private static readonly FieldCodec<InfrTaskPb> _repeated_phoneTasks_codec = FieldCodec.ForMessage<InfrTaskPb>(18u, InfrTaskPb.Parser);

	private readonly RepeatedField<InfrTaskPb> phoneTasks_ = new RepeatedField<InfrTaskPb>();

	public const int UnreadArchivesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unreadArchives_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unreadArchives_ = new RepeatedField<int>();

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnreadArchives => unreadArchives_;

	public static InfrLibraryPb Create()
	{
		return new InfrLibraryPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrLibraryPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrLibraryPb(InfrLibraryPb other)
		: this()
	{
		archiveTasks_ = other.archiveTasks_.Clone();
		phoneTasks_ = other.phoneTasks_.Clone();
		unreadArchives_ = other.unreadArchives_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrLibraryPb Clone()
	{
		return new InfrLibraryPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InfrLibraryPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InfrLibraryPb other)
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
		if (!unreadArchives_.Equals(other.unreadArchives_))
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
		num ^= ((object)unreadArchives_).GetHashCode();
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
		unreadArchives_.WriteTo(ref output, _repeated_unreadArchives_codec);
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
		num += unreadArchives_.CalculateSize(_repeated_unreadArchives_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InfrLibraryPb other)
	{
		if (other != null)
		{
			archiveTasks_.Add((IEnumerable<InfrTaskPb>)other.archiveTasks_);
			phoneTasks_.Add((IEnumerable<InfrTaskPb>)other.phoneTasks_);
			unreadArchives_.Add((IEnumerable<int>)other.unreadArchives_);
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
			case 10u:
				archiveTasks_.AddEntriesFrom(ref input, _repeated_archiveTasks_codec);
				break;
			case 18u:
				phoneTasks_.AddEntriesFrom(ref input, _repeated_phoneTasks_codec);
				break;
			case 24u:
			case 26u:
				unreadArchives_.AddEntriesFrom(ref input, _repeated_unreadArchives_codec);
				break;
			}
		}
	}
}
