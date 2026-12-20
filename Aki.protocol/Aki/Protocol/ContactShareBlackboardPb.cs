using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ContactShareBlackboardPb : IMessage<ContactShareBlackboardPb>, IMessage, IEquatable<ContactShareBlackboardPb>, IDeepCloneable<ContactShareBlackboardPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ShareBlackboardIdFieldNumber = 1;

	private long shareBlackboardId_;

	public const int ParamListFieldNumber = 2;

	private static readonly FieldCodec<BlackboardParam> _repeated_paramList_codec = FieldCodec.ForMessage<BlackboardParam>(18u, BlackboardParam.Parser);

	private readonly RepeatedField<BlackboardParam> paramList_ = new RepeatedField<BlackboardParam>();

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

	public static ContactShareBlackboardPb Create()
	{
		return new ContactShareBlackboardPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContactShareBlackboardPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContactShareBlackboardPb(ContactShareBlackboardPb other)
		: this()
	{
		shareBlackboardId_ = other.shareBlackboardId_;
		paramList_ = other.paramList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContactShareBlackboardPb Clone()
	{
		return new ContactShareBlackboardPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ContactShareBlackboardPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ContactShareBlackboardPb other)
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
			output.WriteRawTag((byte)8);
			output.WriteInt64(ShareBlackboardId);
		}
		paramList_.WriteTo(ref output, _repeated_paramList_codec);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ContactShareBlackboardPb other)
	{
		if (other != null)
		{
			if (other.ShareBlackboardId != 0L)
			{
				ShareBlackboardId = other.ShareBlackboardId;
			}
			paramList_.Add((IEnumerable<BlackboardParam>)other.paramList_);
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
			case 8u:
				ShareBlackboardId = input.ReadInt64();
				break;
			case 18u:
				paramList_.AddEntriesFrom(ref input, _repeated_paramList_codec);
				break;
			}
		}
	}
}
