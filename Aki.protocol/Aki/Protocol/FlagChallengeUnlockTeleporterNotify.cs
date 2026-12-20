using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlagChallengeUnlockTeleporterNotify)]
public sealed class FlagChallengeUnlockTeleporterNotify : IMessage<FlagChallengeUnlockTeleporterNotify>, IMessage, IEquatable<FlagChallengeUnlockTeleporterNotify>, IDeepCloneable<FlagChallengeUnlockTeleporterNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TeleporterIdFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_teleporterId_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> teleporterId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TeleporterId => teleporterId_;

	public static FlagChallengeUnlockTeleporterNotify Create()
	{
		return new FlagChallengeUnlockTeleporterNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeUnlockTeleporterNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeUnlockTeleporterNotify(FlagChallengeUnlockTeleporterNotify other)
		: this()
	{
		teleporterId_ = other.teleporterId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeUnlockTeleporterNotify Clone()
	{
		return new FlagChallengeUnlockTeleporterNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlagChallengeUnlockTeleporterNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlagChallengeUnlockTeleporterNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!teleporterId_.Equals(other.teleporterId_))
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
		num ^= ((object)teleporterId_).GetHashCode();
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
		teleporterId_.WriteTo(ref output, _repeated_teleporterId_codec);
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
		num += teleporterId_.CalculateSize(_repeated_teleporterId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlagChallengeUnlockTeleporterNotify other)
	{
		if (other != null)
		{
			teleporterId_.Add((IEnumerable<int>)other.teleporterId_);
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
			if (num != 88 && num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				teleporterId_.AddEntriesFrom(ref input, _repeated_teleporterId_codec);
			}
		}
	}
}
