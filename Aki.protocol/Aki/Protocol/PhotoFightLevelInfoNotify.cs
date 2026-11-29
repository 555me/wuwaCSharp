using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhotoFightLevelInfoNotify)]
public sealed class PhotoFightLevelInfoNotify : IMessage<PhotoFightLevelInfoNotify>, IMessage, IEquatable<PhotoFightLevelInfoNotify>, IDeepCloneable<PhotoFightLevelInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhotoFightLevelInfosFieldNumber = 11;

	private static readonly FieldCodec<PhotoFightLevelPb> _repeated_photoFightLevelInfos_codec = FieldCodec.ForMessage<PhotoFightLevelPb>(90u, PhotoFightLevelPb.Parser);

	private readonly RepeatedField<PhotoFightLevelPb> photoFightLevelInfos_ = new RepeatedField<PhotoFightLevelPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhotoFightLevelPb> PhotoFightLevelInfos => photoFightLevelInfos_;

	public static PhotoFightLevelInfoNotify Create()
	{
		return new PhotoFightLevelInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoFightLevelInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoFightLevelInfoNotify(PhotoFightLevelInfoNotify other)
		: this()
	{
		photoFightLevelInfos_ = other.photoFightLevelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoFightLevelInfoNotify Clone()
	{
		return new PhotoFightLevelInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhotoFightLevelInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhotoFightLevelInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!photoFightLevelInfos_.Equals(other.photoFightLevelInfos_))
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
		num ^= ((object)photoFightLevelInfos_).GetHashCode();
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
		photoFightLevelInfos_.WriteTo(ref output, _repeated_photoFightLevelInfos_codec);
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
		num += photoFightLevelInfos_.CalculateSize(_repeated_photoFightLevelInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhotoFightLevelInfoNotify other)
	{
		if (other != null)
		{
			photoFightLevelInfos_.Add((IEnumerable<PhotoFightLevelPb>)other.photoFightLevelInfos_);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				photoFightLevelInfos_.AddEntriesFrom(ref input, _repeated_photoFightLevelInfos_codec);
			}
		}
	}
}
