using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ShortMessageUpdateNotify)]
public sealed class ShortMessageUpdateNotify : IMessage<ShortMessageUpdateNotify>, IMessage, IEquatable<ShortMessageUpdateNotify>, IDeepCloneable<ShortMessageUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AddsFieldNumber = 4;

	private static readonly FieldCodec<ShortMessageInfo> _repeated_adds_codec = FieldCodec.ForMessage<ShortMessageInfo>(34u, ShortMessageInfo.Parser);

	private readonly RepeatedField<ShortMessageInfo> adds_ = new RepeatedField<ShortMessageInfo>();

	public const int RemovesFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_removes_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> removes_ = new RepeatedField<int>();

	public const int ReasonFieldNumber = 9;

	private ChangeReason reason_;

	public const int NewPartnerChangeFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_newPartnerChange_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> newPartnerChange_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ShortMessageInfo> Adds => adds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Removes => removes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeReason Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> NewPartnerChange => newPartnerChange_;

	public static ShortMessageUpdateNotify Create()
	{
		return new ShortMessageUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageUpdateNotify(ShortMessageUpdateNotify other)
		: this()
	{
		adds_ = other.adds_.Clone();
		removes_ = other.removes_.Clone();
		reason_ = other.reason_;
		newPartnerChange_ = other.newPartnerChange_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageUpdateNotify Clone()
	{
		return new ShortMessageUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShortMessageUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShortMessageUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!adds_.Equals(other.adds_))
		{
			return false;
		}
		if (!removes_.Equals(other.removes_))
		{
			return false;
		}
		if (Reason != other.Reason)
		{
			return false;
		}
		if (!newPartnerChange_.Equals(other.newPartnerChange_))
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
		num ^= ((object)adds_).GetHashCode();
		num ^= ((object)removes_).GetHashCode();
		if (Reason != ChangeReason.None)
		{
			num ^= Reason.GetHashCode();
		}
		num ^= ((object)newPartnerChange_).GetHashCode();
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
		adds_.WriteTo(ref output, _repeated_adds_codec);
		if (Reason != ChangeReason.None)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)Reason);
		}
		removes_.WriteTo(ref output, _repeated_removes_codec);
		newPartnerChange_.WriteTo(ref output, _repeated_newPartnerChange_codec);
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
		num += adds_.CalculateSize(_repeated_adds_codec);
		num += removes_.CalculateSize(_repeated_removes_codec);
		if (Reason != ChangeReason.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		num += newPartnerChange_.CalculateSize(_repeated_newPartnerChange_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShortMessageUpdateNotify other)
	{
		if (other != null)
		{
			adds_.Add((IEnumerable<ShortMessageInfo>)other.adds_);
			removes_.Add((IEnumerable<int>)other.removes_);
			if (other.Reason != ChangeReason.None)
			{
				Reason = other.Reason;
			}
			newPartnerChange_.Add((IEnumerable<int>)other.newPartnerChange_);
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
				adds_.AddEntriesFrom(ref input, _repeated_adds_codec);
				break;
			case 72u:
				Reason = (ChangeReason)input.ReadEnum();
				break;
			case 96u:
			case 98u:
				removes_.AddEntriesFrom(ref input, _repeated_removes_codec);
				break;
			case 112u:
			case 114u:
				newPartnerChange_.AddEntriesFrom(ref input, _repeated_newPartnerChange_codec);
				break;
			}
		}
	}
}
