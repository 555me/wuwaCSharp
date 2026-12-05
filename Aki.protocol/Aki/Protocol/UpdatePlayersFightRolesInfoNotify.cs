using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UpdatePlayersFightRolesInfoNotify)]
public sealed class UpdatePlayersFightRolesInfoNotify : IMessage<UpdatePlayersFightRolesInfoNotify>, IMessage, IEquatable<UpdatePlayersFightRolesInfoNotify>, IDeepCloneable<UpdatePlayersFightRolesInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayersFightRolesFieldNumber = 14;

	private static readonly FieldCodec<PlayerFightRolesInfo> _repeated_playersFightRoles_codec = FieldCodec.ForMessage<PlayerFightRolesInfo>(114u, PlayerFightRolesInfo.Parser);

	private readonly RepeatedField<PlayerFightRolesInfo> playersFightRoles_ = new RepeatedField<PlayerFightRolesInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PlayerFightRolesInfo> PlayersFightRoles => playersFightRoles_;

	public static UpdatePlayersFightRolesInfoNotify Create()
	{
		return new UpdatePlayersFightRolesInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdatePlayersFightRolesInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdatePlayersFightRolesInfoNotify(UpdatePlayersFightRolesInfoNotify other)
		: this()
	{
		playersFightRoles_ = other.playersFightRoles_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdatePlayersFightRolesInfoNotify Clone()
	{
		return new UpdatePlayersFightRolesInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UpdatePlayersFightRolesInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UpdatePlayersFightRolesInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!playersFightRoles_.Equals(other.playersFightRoles_))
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
		num ^= ((object)playersFightRoles_).GetHashCode();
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
		playersFightRoles_.WriteTo(ref output, _repeated_playersFightRoles_codec);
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
		num += playersFightRoles_.CalculateSize(_repeated_playersFightRoles_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UpdatePlayersFightRolesInfoNotify other)
	{
		if (other != null)
		{
			playersFightRoles_.Add((IEnumerable<PlayerFightRolesInfo>)other.playersFightRoles_);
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
			if (num != 114)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				playersFightRoles_.AddEntriesFrom(ref input, _repeated_playersFightRoles_codec);
			}
		}
	}
}
