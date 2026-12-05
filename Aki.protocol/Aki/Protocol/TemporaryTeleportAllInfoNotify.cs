using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TemporaryTeleportAllInfoNotify)]
public sealed class TemporaryTeleportAllInfoNotify : IMessage<TemporaryTeleportAllInfoNotify>, IMessage, IEquatable<TemporaryTeleportAllInfoNotify>, IDeepCloneable<TemporaryTeleportAllInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AllTemporaryTeleportInfoFieldNumber = 11;

	private static readonly FieldCodec<TemporaryTeleportInfo> _repeated_allTemporaryTeleportInfo_codec = FieldCodec.ForMessage<TemporaryTeleportInfo>(90u, TemporaryTeleportInfo.Parser);

	private readonly RepeatedField<TemporaryTeleportInfo> allTemporaryTeleportInfo_ = new RepeatedField<TemporaryTeleportInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TemporaryTeleportInfo> AllTemporaryTeleportInfo => allTemporaryTeleportInfo_;

	public static TemporaryTeleportAllInfoNotify Create()
	{
		return new TemporaryTeleportAllInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemporaryTeleportAllInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemporaryTeleportAllInfoNotify(TemporaryTeleportAllInfoNotify other)
		: this()
	{
		allTemporaryTeleportInfo_ = other.allTemporaryTeleportInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemporaryTeleportAllInfoNotify Clone()
	{
		return new TemporaryTeleportAllInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TemporaryTeleportAllInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TemporaryTeleportAllInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!allTemporaryTeleportInfo_.Equals(other.allTemporaryTeleportInfo_))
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
		num ^= ((object)allTemporaryTeleportInfo_).GetHashCode();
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
		allTemporaryTeleportInfo_.WriteTo(ref output, _repeated_allTemporaryTeleportInfo_codec);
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
		num += allTemporaryTeleportInfo_.CalculateSize(_repeated_allTemporaryTeleportInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TemporaryTeleportAllInfoNotify other)
	{
		if (other != null)
		{
			allTemporaryTeleportInfo_.Add((IEnumerable<TemporaryTeleportInfo>)other.allTemporaryTeleportInfo_);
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
				allTemporaryTeleportInfo_.AddEntriesFrom(ref input, _repeated_allTemporaryTeleportInfo_codec);
			}
		}
	}
}
