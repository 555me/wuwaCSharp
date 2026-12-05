using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewTowerMedalInfoResponse)]
public sealed class NewTowerMedalInfoResponse : IMessage<NewTowerMedalInfoResponse>, IMessage, IEquatable<NewTowerMedalInfoResponse>, IDeepCloneable<NewTowerMedalInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NewTowerMedalInfosFieldNumber = 13;

	private static readonly FieldCodec<NewTowerMedalInfo> _repeated_newTowerMedalInfos_codec = FieldCodec.ForMessage<NewTowerMedalInfo>(106u, NewTowerMedalInfo.Parser);

	private readonly RepeatedField<NewTowerMedalInfo> newTowerMedalInfos_ = new RepeatedField<NewTowerMedalInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NewTowerMedalInfo> NewTowerMedalInfos => newTowerMedalInfos_;

	public static NewTowerMedalInfoResponse Create()
	{
		return new NewTowerMedalInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerMedalInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerMedalInfoResponse(NewTowerMedalInfoResponse other)
		: this()
	{
		newTowerMedalInfos_ = other.newTowerMedalInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerMedalInfoResponse Clone()
	{
		return new NewTowerMedalInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTowerMedalInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTowerMedalInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!newTowerMedalInfos_.Equals(other.newTowerMedalInfos_))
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
		num ^= ((object)newTowerMedalInfos_).GetHashCode();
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
		newTowerMedalInfos_.WriteTo(ref output, _repeated_newTowerMedalInfos_codec);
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
		num += newTowerMedalInfos_.CalculateSize(_repeated_newTowerMedalInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTowerMedalInfoResponse other)
	{
		if (other != null)
		{
			newTowerMedalInfos_.Add((IEnumerable<NewTowerMedalInfo>)other.newTowerMedalInfos_);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				newTowerMedalInfos_.AddEntriesFrom(ref input, _repeated_newTowerMedalInfos_codec);
			}
		}
	}
}
