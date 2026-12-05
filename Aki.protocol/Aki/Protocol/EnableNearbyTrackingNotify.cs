using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EnableNearbyTrackingNotify)]
public sealed class EnableNearbyTrackingNotify : IMessage<EnableNearbyTrackingNotify>, IMessage, IEquatable<EnableNearbyTrackingNotify>, IDeepCloneable<EnableNearbyTrackingNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdsFieldNumber = 5;

	private static readonly FieldCodec<long> _repeated_entityIds_codec = FieldCodec.ForInt64(42u);

	private readonly RepeatedField<long> entityIds_ = new RepeatedField<long>();

	public const int IsEnableFieldNumber = 8;

	private bool isEnable_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> EntityIds => entityIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsEnable
	{
		get
		{
			return isEnable_;
		}
		set
		{
			isEnable_ = value;
		}
	}

	public static EnableNearbyTrackingNotify Create()
	{
		return new EnableNearbyTrackingNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnableNearbyTrackingNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnableNearbyTrackingNotify(EnableNearbyTrackingNotify other)
		: this()
	{
		entityIds_ = other.entityIds_.Clone();
		isEnable_ = other.isEnable_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnableNearbyTrackingNotify Clone()
	{
		return new EnableNearbyTrackingNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EnableNearbyTrackingNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EnableNearbyTrackingNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!entityIds_.Equals(other.entityIds_))
		{
			return false;
		}
		if (IsEnable != other.IsEnable)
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
		num ^= ((object)entityIds_).GetHashCode();
		if (IsEnable)
		{
			num ^= IsEnable.GetHashCode();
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
		entityIds_.WriteTo(ref output, _repeated_entityIds_codec);
		if (IsEnable)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsEnable);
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
		num += entityIds_.CalculateSize(_repeated_entityIds_codec);
		if (IsEnable)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EnableNearbyTrackingNotify other)
	{
		if (other != null)
		{
			entityIds_.Add((IEnumerable<long>)other.entityIds_);
			if (other.IsEnable)
			{
				IsEnable = other.IsEnable;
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
			case 40u:
			case 42u:
				entityIds_.AddEntriesFrom(ref input, _repeated_entityIds_codec);
				break;
			case 64u:
				IsEnable = input.ReadBool();
				break;
			}
		}
	}
}
