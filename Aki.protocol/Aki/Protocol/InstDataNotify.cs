using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InstDataNotify)]
public sealed class InstDataNotify : IMessage<InstDataNotify>, IMessage, IEquatable<InstDataNotify>, IDeepCloneable<InstDataNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EnterInfosFieldNumber = 15;

	private static readonly FieldCodec<InstEnterInfoPb> _repeated_enterInfos_codec = FieldCodec.ForMessage<InstEnterInfoPb>(122u, InstEnterInfoPb.Parser);

	private readonly RepeatedField<InstEnterInfoPb> enterInfos_ = new RepeatedField<InstEnterInfoPb>();

	public const int PassedInstanceIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_passedInstanceIds_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> passedInstanceIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<InstEnterInfoPb> EnterInfos => enterInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PassedInstanceIds => passedInstanceIds_;

	public static InstDataNotify Create()
	{
		return new InstDataNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstDataNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstDataNotify(InstDataNotify other)
		: this()
	{
		enterInfos_ = other.enterInfos_.Clone();
		passedInstanceIds_ = other.passedInstanceIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstDataNotify Clone()
	{
		return new InstDataNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InstDataNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InstDataNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!enterInfos_.Equals(other.enterInfos_))
		{
			return false;
		}
		if (!passedInstanceIds_.Equals(other.passedInstanceIds_))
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
		num ^= ((object)enterInfos_).GetHashCode();
		num ^= ((object)passedInstanceIds_).GetHashCode();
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
		passedInstanceIds_.WriteTo(ref output, _repeated_passedInstanceIds_codec);
		enterInfos_.WriteTo(ref output, _repeated_enterInfos_codec);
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
		num += enterInfos_.CalculateSize(_repeated_enterInfos_codec);
		num += passedInstanceIds_.CalculateSize(_repeated_passedInstanceIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InstDataNotify other)
	{
		if (other != null)
		{
			enterInfos_.Add((IEnumerable<InstEnterInfoPb>)other.enterInfos_);
			passedInstanceIds_.Add((IEnumerable<int>)other.passedInstanceIds_);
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
			case 88u:
			case 90u:
				passedInstanceIds_.AddEntriesFrom(ref input, _repeated_passedInstanceIds_codec);
				break;
			case 122u:
				enterInfos_.AddEntriesFrom(ref input, _repeated_enterInfos_codec);
				break;
			}
		}
	}
}
