using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomInteractionSkinChangeRequest)]
public sealed class PhantomInteractionSkinChangeRequest : IMessage<PhantomInteractionSkinChangeRequest>, IMessage, IEquatable<PhantomInteractionSkinChangeRequest>, IDeepCloneable<PhantomInteractionSkinChangeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkinChangeInfosFieldNumber = 2;

	private static readonly FieldCodec<SkinChangeInfo> _repeated_skinChangeInfos_codec = FieldCodec.ForMessage<SkinChangeInfo>(18u, SkinChangeInfo.Parser);

	private readonly RepeatedField<SkinChangeInfo> skinChangeInfos_ = new RepeatedField<SkinChangeInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SkinChangeInfo> SkinChangeInfos => skinChangeInfos_;

	public static PhantomInteractionSkinChangeRequest Create()
	{
		return new PhantomInteractionSkinChangeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomInteractionSkinChangeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomInteractionSkinChangeRequest(PhantomInteractionSkinChangeRequest other)
		: this()
	{
		skinChangeInfos_ = other.skinChangeInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomInteractionSkinChangeRequest Clone()
	{
		return new PhantomInteractionSkinChangeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomInteractionSkinChangeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomInteractionSkinChangeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!skinChangeInfos_.Equals(other.skinChangeInfos_))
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
		num ^= ((object)skinChangeInfos_).GetHashCode();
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
		skinChangeInfos_.WriteTo(ref output, _repeated_skinChangeInfos_codec);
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
		num += skinChangeInfos_.CalculateSize(_repeated_skinChangeInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomInteractionSkinChangeRequest other)
	{
		if (other != null)
		{
			skinChangeInfos_.Add((IEnumerable<SkinChangeInfo>)other.skinChangeInfos_);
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
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				skinChangeInfos_.AddEntriesFrom(ref input, _repeated_skinChangeInfos_codec);
			}
		}
	}
}
