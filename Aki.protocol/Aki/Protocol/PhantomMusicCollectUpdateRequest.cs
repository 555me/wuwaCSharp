using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomMusicCollectUpdateRequest)]
public sealed class PhantomMusicCollectUpdateRequest : IMessage<PhantomMusicCollectUpdateRequest>, IMessage, IEquatable<PhantomMusicCollectUpdateRequest>, IDeepCloneable<PhantomMusicCollectUpdateRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CollectMusicIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_collectMusicIds_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> collectMusicIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CollectMusicIds => collectMusicIds_;

	public static PhantomMusicCollectUpdateRequest Create()
	{
		return new PhantomMusicCollectUpdateRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomMusicCollectUpdateRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomMusicCollectUpdateRequest(PhantomMusicCollectUpdateRequest other)
		: this()
	{
		collectMusicIds_ = other.collectMusicIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomMusicCollectUpdateRequest Clone()
	{
		return new PhantomMusicCollectUpdateRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomMusicCollectUpdateRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomMusicCollectUpdateRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!collectMusicIds_.Equals(other.collectMusicIds_))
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
		num ^= ((object)collectMusicIds_).GetHashCode();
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
		collectMusicIds_.WriteTo(ref output, _repeated_collectMusicIds_codec);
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
		num += collectMusicIds_.CalculateSize(_repeated_collectMusicIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomMusicCollectUpdateRequest other)
	{
		if (other != null)
		{
			collectMusicIds_.Add((IEnumerable<int>)other.collectMusicIds_);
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
			if (num != 104 && num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				collectMusicIds_.AddEntriesFrom(ref input, _repeated_collectMusicIds_codec);
			}
		}
	}
}
