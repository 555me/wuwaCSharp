using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerXboxBlockListRequest)]
public sealed class PlayerXboxBlockListRequest : IMessage<PlayerXboxBlockListRequest>, IMessage, IEquatable<PlayerXboxBlockListRequest>, IDeepCloneable<PlayerXboxBlockListRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int XboxAccountIdsFieldNumber = 14;

	private static readonly FieldCodec<string> _repeated_xboxAccountIds_codec = FieldCodec.ForString(114u);

	private readonly RepeatedField<string> xboxAccountIds_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> XboxAccountIds => xboxAccountIds_;

	public static PlayerXboxBlockListRequest Create()
	{
		return new PlayerXboxBlockListRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerXboxBlockListRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerXboxBlockListRequest(PlayerXboxBlockListRequest other)
		: this()
	{
		xboxAccountIds_ = other.xboxAccountIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerXboxBlockListRequest Clone()
	{
		return new PlayerXboxBlockListRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerXboxBlockListRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerXboxBlockListRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!xboxAccountIds_.Equals(other.xboxAccountIds_))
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
		num ^= ((object)xboxAccountIds_).GetHashCode();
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
		xboxAccountIds_.WriteTo(ref output, _repeated_xboxAccountIds_codec);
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
		num += xboxAccountIds_.CalculateSize(_repeated_xboxAccountIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerXboxBlockListRequest other)
	{
		if (other != null)
		{
			xboxAccountIds_.Add((IEnumerable<string>)other.xboxAccountIds_);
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
			if (num != 114)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				xboxAccountIds_.AddEntriesFrom(ref input, _repeated_xboxAccountIds_codec);
			}
		}
	}
}
