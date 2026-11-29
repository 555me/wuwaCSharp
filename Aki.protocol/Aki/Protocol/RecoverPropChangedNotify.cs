using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RecoverPropChangedNotify)]
public sealed class RecoverPropChangedNotify : IMessage<RecoverPropChangedNotify>, IMessage, IEquatable<RecoverPropChangedNotify>, IDeepCloneable<RecoverPropChangedNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AttributesFieldNumber = 4;

	private static readonly FieldCodec<RecoverAttr> _repeated_attributes_codec = FieldCodec.ForMessage<RecoverAttr>(34u, RecoverAttr.Parser);

	private readonly RepeatedField<RecoverAttr> attributes_ = new RepeatedField<RecoverAttr>();

	public const int CurTimeFieldNumber = 14;

	private long curTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RecoverAttr> Attributes => attributes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CurTime
	{
		get
		{
			return curTime_;
		}
		set
		{
			curTime_ = value;
		}
	}

	public static RecoverPropChangedNotify Create()
	{
		return new RecoverPropChangedNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecoverPropChangedNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecoverPropChangedNotify(RecoverPropChangedNotify other)
		: this()
	{
		attributes_ = other.attributes_.Clone();
		curTime_ = other.curTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecoverPropChangedNotify Clone()
	{
		return new RecoverPropChangedNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RecoverPropChangedNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RecoverPropChangedNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!attributes_.Equals(other.attributes_))
		{
			return false;
		}
		if (CurTime != other.CurTime)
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
		num ^= ((object)attributes_).GetHashCode();
		if (CurTime != 0L)
		{
			num ^= CurTime.GetHashCode();
		}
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
		attributes_.WriteTo(ref output, _repeated_attributes_codec);
		if (CurTime != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(CurTime);
		}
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
		num += attributes_.CalculateSize(_repeated_attributes_codec);
		if (CurTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RecoverPropChangedNotify other)
	{
		if (other != null)
		{
			attributes_.Add((IEnumerable<RecoverAttr>)other.attributes_);
			if (other.CurTime != 0L)
			{
				CurTime = other.CurTime;
			}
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
			case 34u:
				attributes_.AddEntriesFrom(ref input, _repeated_attributes_codec);
				break;
			case 112u:
				CurTime = input.ReadInt64();
				break;
			}
		}
	}
}
