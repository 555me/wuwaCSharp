using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryItemCollectionInfoUpdateNotify)]
public sealed class HonamiStoryItemCollectionInfoUpdateNotify : IMessage<HonamiStoryItemCollectionInfoUpdateNotify>, IMessage, IEquatable<HonamiStoryItemCollectionInfoUpdateNotify>, IDeepCloneable<HonamiStoryItemCollectionInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HonamiStoryItemCollectionInfosFieldNumber = 10;

	private static readonly FieldCodec<HonamiStoryItemCollectionInfo> _repeated_honamiStoryItemCollectionInfos_codec = FieldCodec.ForMessage<HonamiStoryItemCollectionInfo>(82u, HonamiStoryItemCollectionInfo.Parser);

	private readonly RepeatedField<HonamiStoryItemCollectionInfo> honamiStoryItemCollectionInfos_ = new RepeatedField<HonamiStoryItemCollectionInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HonamiStoryItemCollectionInfo> HonamiStoryItemCollectionInfos => honamiStoryItemCollectionInfos_;

	public static HonamiStoryItemCollectionInfoUpdateNotify Create()
	{
		return new HonamiStoryItemCollectionInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryItemCollectionInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryItemCollectionInfoUpdateNotify(HonamiStoryItemCollectionInfoUpdateNotify other)
		: this()
	{
		honamiStoryItemCollectionInfos_ = other.honamiStoryItemCollectionInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryItemCollectionInfoUpdateNotify Clone()
	{
		return new HonamiStoryItemCollectionInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryItemCollectionInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryItemCollectionInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!honamiStoryItemCollectionInfos_.Equals(other.honamiStoryItemCollectionInfos_))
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
		num ^= ((object)honamiStoryItemCollectionInfos_).GetHashCode();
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
		honamiStoryItemCollectionInfos_.WriteTo(ref output, _repeated_honamiStoryItemCollectionInfos_codec);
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
		num += honamiStoryItemCollectionInfos_.CalculateSize(_repeated_honamiStoryItemCollectionInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryItemCollectionInfoUpdateNotify other)
	{
		if (other != null)
		{
			honamiStoryItemCollectionInfos_.Add((IEnumerable<HonamiStoryItemCollectionInfo>)other.honamiStoryItemCollectionInfos_);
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
			if (num != 82)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				honamiStoryItemCollectionInfos_.AddEntriesFrom(ref input, _repeated_honamiStoryItemCollectionInfos_codec);
			}
		}
	}
}
