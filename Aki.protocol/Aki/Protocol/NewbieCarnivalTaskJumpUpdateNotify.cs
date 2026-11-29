using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewbieCarnivalTaskJumpUpdateNotify)]
public sealed class NewbieCarnivalTaskJumpUpdateNotify : IMessage<NewbieCarnivalTaskJumpUpdateNotify>, IMessage, IEquatable<NewbieCarnivalTaskJumpUpdateNotify>, IDeepCloneable<NewbieCarnivalTaskJumpUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int JumpTaskIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_jumpTaskIds_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> jumpTaskIds_ = new RepeatedField<int>();

	public const int JumpTaskCondInfosFieldNumber = 7;

	private static readonly FieldCodec<JumpTaskCondInfo> _repeated_jumpTaskCondInfos_codec = FieldCodec.ForMessage<JumpTaskCondInfo>(58u, JumpTaskCondInfo.Parser);

	private readonly RepeatedField<JumpTaskCondInfo> jumpTaskCondInfos_ = new RepeatedField<JumpTaskCondInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> JumpTaskIds => jumpTaskIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JumpTaskCondInfo> JumpTaskCondInfos => jumpTaskCondInfos_;

	public static NewbieCarnivalTaskJumpUpdateNotify Create()
	{
		return new NewbieCarnivalTaskJumpUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieCarnivalTaskJumpUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieCarnivalTaskJumpUpdateNotify(NewbieCarnivalTaskJumpUpdateNotify other)
		: this()
	{
		jumpTaskIds_ = other.jumpTaskIds_.Clone();
		jumpTaskCondInfos_ = other.jumpTaskCondInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieCarnivalTaskJumpUpdateNotify Clone()
	{
		return new NewbieCarnivalTaskJumpUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewbieCarnivalTaskJumpUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewbieCarnivalTaskJumpUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!jumpTaskIds_.Equals(other.jumpTaskIds_))
		{
			return false;
		}
		if (!jumpTaskCondInfos_.Equals(other.jumpTaskCondInfos_))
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
		num ^= ((object)jumpTaskIds_).GetHashCode();
		num ^= ((object)jumpTaskCondInfos_).GetHashCode();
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
		jumpTaskCondInfos_.WriteTo(ref output, _repeated_jumpTaskCondInfos_codec);
		jumpTaskIds_.WriteTo(ref output, _repeated_jumpTaskIds_codec);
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
		num += jumpTaskIds_.CalculateSize(_repeated_jumpTaskIds_codec);
		num += jumpTaskCondInfos_.CalculateSize(_repeated_jumpTaskCondInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewbieCarnivalTaskJumpUpdateNotify other)
	{
		if (other != null)
		{
			jumpTaskIds_.Add((IEnumerable<int>)other.jumpTaskIds_);
			jumpTaskCondInfos_.Add((IEnumerable<JumpTaskCondInfo>)other.jumpTaskCondInfos_);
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
			case 58u:
				jumpTaskCondInfos_.AddEntriesFrom(ref input, _repeated_jumpTaskCondInfos_codec);
				break;
			case 104u:
			case 106u:
				jumpTaskIds_.AddEntriesFrom(ref input, _repeated_jumpTaskIds_codec);
				break;
			}
		}
	}
}
