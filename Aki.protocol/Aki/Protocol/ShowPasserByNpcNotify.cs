using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ShowPasserByNpcNotify)]
public sealed class ShowPasserByNpcNotify : IMessage<ShowPasserByNpcNotify>, IMessage, IEquatable<ShowPasserByNpcNotify>, IDeepCloneable<ShowPasserByNpcNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsHideFieldNumber = 5;

	private bool isHide_;

	public const int EntityIdsFieldNumber = 6;

	private static readonly FieldCodec<long> _repeated_entityIds_codec = FieldCodec.ForInt64(50u);

	private readonly RepeatedField<long> entityIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsHide
	{
		get
		{
			return isHide_;
		}
		set
		{
			isHide_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> EntityIds => entityIds_;

	public static ShowPasserByNpcNotify Create()
	{
		return new ShowPasserByNpcNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShowPasserByNpcNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShowPasserByNpcNotify(ShowPasserByNpcNotify other)
		: this()
	{
		isHide_ = other.isHide_;
		entityIds_ = other.entityIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShowPasserByNpcNotify Clone()
	{
		return new ShowPasserByNpcNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShowPasserByNpcNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShowPasserByNpcNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsHide != other.IsHide)
		{
			return false;
		}
		if (!entityIds_.Equals(other.entityIds_))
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
		if (IsHide)
		{
			num ^= IsHide.GetHashCode();
		}
		num ^= ((object)entityIds_).GetHashCode();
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
		if (IsHide)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsHide);
		}
		entityIds_.WriteTo(ref output, _repeated_entityIds_codec);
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
		if (IsHide)
		{
			num += 2;
		}
		num += entityIds_.CalculateSize(_repeated_entityIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShowPasserByNpcNotify other)
	{
		if (other != null)
		{
			if (other.IsHide)
			{
				IsHide = other.IsHide;
			}
			entityIds_.Add((IEnumerable<long>)other.entityIds_);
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
			case 40u:
				IsHide = input.ReadBool();
				break;
			case 48u:
			case 50u:
				entityIds_.AddEntriesFrom(ref input, _repeated_entityIds_codec);
				break;
			}
		}
	}
}
