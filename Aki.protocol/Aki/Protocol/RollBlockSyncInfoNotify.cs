using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RollBlockSyncInfoNotify)]
public sealed class RollBlockSyncInfoNotify : IMessage<RollBlockSyncInfoNotify>, IMessage, IEquatable<RollBlockSyncInfoNotify>, IDeepCloneable<RollBlockSyncInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FullInfosFieldNumber = 15;

	private static readonly FieldCodec<RollBlockGamePlayPbInfo> _repeated_fullInfos_codec = FieldCodec.ForMessage<RollBlockGamePlayPbInfo>(122u, RollBlockGamePlayPbInfo.Parser);

	private readonly RepeatedField<RollBlockGamePlayPbInfo> fullInfos_ = new RepeatedField<RollBlockGamePlayPbInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RollBlockGamePlayPbInfo> FullInfos => fullInfos_;

	public static RollBlockSyncInfoNotify Create()
	{
		return new RollBlockSyncInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockSyncInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockSyncInfoNotify(RollBlockSyncInfoNotify other)
		: this()
	{
		fullInfos_ = other.fullInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockSyncInfoNotify Clone()
	{
		return new RollBlockSyncInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RollBlockSyncInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RollBlockSyncInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!fullInfos_.Equals(other.fullInfos_))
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
		num ^= ((object)fullInfos_).GetHashCode();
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
		fullInfos_.WriteTo(ref output, _repeated_fullInfos_codec);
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
		num += fullInfos_.CalculateSize(_repeated_fullInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RollBlockSyncInfoNotify other)
	{
		if (other != null)
		{
			fullInfos_.Add((IEnumerable<RollBlockGamePlayPbInfo>)other.fullInfos_);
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
			if (num != 122)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				fullInfos_.AddEntriesFrom(ref input, _repeated_fullInfos_codec);
			}
		}
	}
}
