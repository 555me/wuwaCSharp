using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlowShowEntityNotify)]
public sealed class FlowShowEntityNotify : IMessage<FlowShowEntityNotify>, IMessage, IEquatable<FlowShowEntityNotify>, IDeepCloneable<FlowShowEntityNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsHideFieldNumber = 13;

	private bool isHide_;

	public const int EntityIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_entityIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> entityIds_ = new RepeatedField<int>();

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
	public RepeatedField<int> EntityIds => entityIds_;

	public static FlowShowEntityNotify Create()
	{
		return new FlowShowEntityNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowShowEntityNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowShowEntityNotify(FlowShowEntityNotify other)
		: this()
	{
		isHide_ = other.isHide_;
		entityIds_ = other.entityIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowShowEntityNotify Clone()
	{
		return new FlowShowEntityNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowShowEntityNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowShowEntityNotify other)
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
		entityIds_.WriteTo(ref output, _repeated_entityIds_codec);
		if (IsHide)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(IsHide);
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
	public void MergeFrom(FlowShowEntityNotify other)
	{
		if (other != null)
		{
			if (other.IsHide)
			{
				IsHide = other.IsHide;
			}
			entityIds_.Add((IEnumerable<int>)other.entityIds_);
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
			case 10u:
				entityIds_.AddEntriesFrom(ref input, _repeated_entityIds_codec);
				break;
			case 104u:
				IsHide = input.ReadBool();
				break;
			}
		}
	}
}
