using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerHeadAddNotify)]
public sealed class PlayerHeadAddNotify : IMessage<PlayerHeadAddNotify>, IMessage, IEquatable<PlayerHeadAddNotify>, IDeepCloneable<PlayerHeadAddNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AddPlayerHeadIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_addPlayerHeadIds_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> addPlayerHeadIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AddPlayerHeadIds => addPlayerHeadIds_;

	public static PlayerHeadAddNotify Create()
	{
		return new PlayerHeadAddNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerHeadAddNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerHeadAddNotify(PlayerHeadAddNotify other)
		: this()
	{
		addPlayerHeadIds_ = other.addPlayerHeadIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerHeadAddNotify Clone()
	{
		return new PlayerHeadAddNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerHeadAddNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerHeadAddNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!addPlayerHeadIds_.Equals(other.addPlayerHeadIds_))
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
		num ^= ((object)addPlayerHeadIds_).GetHashCode();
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
		addPlayerHeadIds_.WriteTo(ref output, _repeated_addPlayerHeadIds_codec);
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
		num += addPlayerHeadIds_.CalculateSize(_repeated_addPlayerHeadIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerHeadAddNotify other)
	{
		if (other != null)
		{
			addPlayerHeadIds_.Add((IEnumerable<int>)other.addPlayerHeadIds_);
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
				addPlayerHeadIds_.AddEntriesFrom(ref input, _repeated_addPlayerHeadIds_codec);
			}
		}
	}
}
