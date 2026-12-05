using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleChangeUnlockNotify)]
public sealed class RoleChangeUnlockNotify : IMessage<RoleChangeUnlockNotify>, IMessage, IEquatable<RoleChangeUnlockNotify>, IDeepCloneable<RoleChangeUnlockNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockRoleIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unlockRoleIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unlockRoleIds_ = new RepeatedField<int>();

	public const int CanChangeSexTimeFieldNumber = 14;

	private long canChangeSexTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockRoleIds => unlockRoleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CanChangeSexTime
	{
		get
		{
			return canChangeSexTime_;
		}
		set
		{
			canChangeSexTime_ = value;
		}
	}

	public static RoleChangeUnlockNotify Create()
	{
		return new RoleChangeUnlockNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleChangeUnlockNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleChangeUnlockNotify(RoleChangeUnlockNotify other)
		: this()
	{
		unlockRoleIds_ = other.unlockRoleIds_.Clone();
		canChangeSexTime_ = other.canChangeSexTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleChangeUnlockNotify Clone()
	{
		return new RoleChangeUnlockNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleChangeUnlockNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleChangeUnlockNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!unlockRoleIds_.Equals(other.unlockRoleIds_))
		{
			return false;
		}
		if (CanChangeSexTime != other.CanChangeSexTime)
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
		num ^= ((object)unlockRoleIds_).GetHashCode();
		if (CanChangeSexTime != 0L)
		{
			num ^= CanChangeSexTime.GetHashCode();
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
		unlockRoleIds_.WriteTo(ref output, _repeated_unlockRoleIds_codec);
		if (CanChangeSexTime != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(CanChangeSexTime);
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
		num += unlockRoleIds_.CalculateSize(_repeated_unlockRoleIds_codec);
		if (CanChangeSexTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CanChangeSexTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleChangeUnlockNotify other)
	{
		if (other != null)
		{
			unlockRoleIds_.Add((IEnumerable<int>)other.unlockRoleIds_);
			if (other.CanChangeSexTime != 0L)
			{
				CanChangeSexTime = other.CanChangeSexTime;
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
			case 24u:
			case 26u:
				unlockRoleIds_.AddEntriesFrom(ref input, _repeated_unlockRoleIds_codec);
				break;
			case 112u:
				CanChangeSexTime = input.ReadInt64();
				break;
			}
		}
	}
}
