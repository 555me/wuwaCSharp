using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ExhibitionItemSaveRequest)]
public sealed class ExhibitionItemSaveRequest : IMessage<ExhibitionItemSaveRequest>, IMessage, IEquatable<ExhibitionItemSaveRequest>, IDeepCloneable<ExhibitionItemSaveRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityItemBundleInfosFieldNumber = 11;

	private static readonly FieldCodec<EntityItemBundleInfo> _repeated_entityItemBundleInfos_codec = FieldCodec.ForMessage<EntityItemBundleInfo>(90u, EntityItemBundleInfo.Parser);

	private readonly RepeatedField<EntityItemBundleInfo> entityItemBundleInfos_ = new RepeatedField<EntityItemBundleInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EntityItemBundleInfo> EntityItemBundleInfos => entityItemBundleInfos_;

	public static ExhibitionItemSaveRequest Create()
	{
		return new ExhibitionItemSaveRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExhibitionItemSaveRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExhibitionItemSaveRequest(ExhibitionItemSaveRequest other)
		: this()
	{
		entityItemBundleInfos_ = other.entityItemBundleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExhibitionItemSaveRequest Clone()
	{
		return new ExhibitionItemSaveRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ExhibitionItemSaveRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ExhibitionItemSaveRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!entityItemBundleInfos_.Equals(other.entityItemBundleInfos_))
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
		num ^= ((object)entityItemBundleInfos_).GetHashCode();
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
		entityItemBundleInfos_.WriteTo(ref output, _repeated_entityItemBundleInfos_codec);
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
		num += entityItemBundleInfos_.CalculateSize(_repeated_entityItemBundleInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ExhibitionItemSaveRequest other)
	{
		if (other != null)
		{
			entityItemBundleInfos_.Add((IEnumerable<EntityItemBundleInfo>)other.entityItemBundleInfos_);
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
				entityItemBundleInfos_.AddEntriesFrom(ref input, _repeated_entityItemBundleInfos_codec);
			}
		}
	}
}
