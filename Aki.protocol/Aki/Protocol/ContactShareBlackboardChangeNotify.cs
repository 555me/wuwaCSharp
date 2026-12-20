using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ContactShareBlackboardChangeNotify)]
public sealed class ContactShareBlackboardChangeNotify : IMessage<ContactShareBlackboardChangeNotify>, IMessage, IEquatable<ContactShareBlackboardChangeNotify>, IDeepCloneable<ContactShareBlackboardChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ShareBlackboardIdFieldNumber = 3;

	private long shareBlackboardId_;

	public const int ParamListFieldNumber = 5;

	private static readonly FieldCodec<BlackboardParam> _repeated_paramList_codec = FieldCodec.ForMessage<BlackboardParam>(42u, BlackboardParam.Parser);

	private readonly RepeatedField<BlackboardParam> paramList_ = new RepeatedField<BlackboardParam>();

	public const int RemoveKeysFieldNumber = 14;

	private static readonly FieldCodec<string> _repeated_removeKeys_codec = FieldCodec.ForString(114u);

	private readonly RepeatedField<string> removeKeys_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ShareBlackboardId
	{
		get
		{
			return shareBlackboardId_;
		}
		set
		{
			shareBlackboardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BlackboardParam> ParamList => paramList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> RemoveKeys => removeKeys_;

	public static ContactShareBlackboardChangeNotify Create()
	{
		return new ContactShareBlackboardChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContactShareBlackboardChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContactShareBlackboardChangeNotify(ContactShareBlackboardChangeNotify other)
		: this()
	{
		shareBlackboardId_ = other.shareBlackboardId_;
		paramList_ = other.paramList_.Clone();
		removeKeys_ = other.removeKeys_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContactShareBlackboardChangeNotify Clone()
	{
		return new ContactShareBlackboardChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ContactShareBlackboardChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ContactShareBlackboardChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ShareBlackboardId != other.ShareBlackboardId)
		{
			return false;
		}
		if (!paramList_.Equals(other.paramList_))
		{
			return false;
		}
		if (!removeKeys_.Equals(other.removeKeys_))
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
		if (ShareBlackboardId != 0L)
		{
			num ^= ShareBlackboardId.GetHashCode();
		}
		num ^= ((object)paramList_).GetHashCode();
		num ^= ((object)removeKeys_).GetHashCode();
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
		if (ShareBlackboardId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(ShareBlackboardId);
		}
		paramList_.WriteTo(ref output, _repeated_paramList_codec);
		removeKeys_.WriteTo(ref output, _repeated_removeKeys_codec);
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
		if (ShareBlackboardId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ShareBlackboardId);
		}
		num += paramList_.CalculateSize(_repeated_paramList_codec);
		num += removeKeys_.CalculateSize(_repeated_removeKeys_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ContactShareBlackboardChangeNotify other)
	{
		if (other != null)
		{
			if (other.ShareBlackboardId != 0L)
			{
				ShareBlackboardId = other.ShareBlackboardId;
			}
			paramList_.Add((IEnumerable<BlackboardParam>)other.paramList_);
			removeKeys_.Add((IEnumerable<string>)other.removeKeys_);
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
			case 24u:
				ShareBlackboardId = input.ReadInt64();
				break;
			case 42u:
				paramList_.AddEntriesFrom(ref input, _repeated_paramList_codec);
				break;
			case 114u:
				removeKeys_.AddEntriesFrom(ref input, _repeated_removeKeys_codec);
				break;
			}
		}
	}
}
