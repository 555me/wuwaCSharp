using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerRoleVoiceSetRequest)]
public sealed class PlayerRoleVoiceSetRequest : IMessage<PlayerRoleVoiceSetRequest>, IMessage, IEquatable<PlayerRoleVoiceSetRequest>, IDeepCloneable<PlayerRoleVoiceSetRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleVoicesFieldNumber = 11;

	private static readonly FieldCodec<RoleVoiceSetting> _repeated_roleVoices_codec = FieldCodec.ForMessage<RoleVoiceSetting>(90u, RoleVoiceSetting.Parser);

	private readonly RepeatedField<RoleVoiceSetting> roleVoices_ = new RepeatedField<RoleVoiceSetting>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleVoiceSetting> RoleVoices => roleVoices_;

	public static PlayerRoleVoiceSetRequest Create()
	{
		return new PlayerRoleVoiceSetRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerRoleVoiceSetRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerRoleVoiceSetRequest(PlayerRoleVoiceSetRequest other)
		: this()
	{
		roleVoices_ = other.roleVoices_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerRoleVoiceSetRequest Clone()
	{
		return new PlayerRoleVoiceSetRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerRoleVoiceSetRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerRoleVoiceSetRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roleVoices_.Equals(other.roleVoices_))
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
		num ^= ((object)roleVoices_).GetHashCode();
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
		roleVoices_.WriteTo(ref output, _repeated_roleVoices_codec);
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
		num += roleVoices_.CalculateSize(_repeated_roleVoices_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerRoleVoiceSetRequest other)
	{
		if (other != null)
		{
			roleVoices_.Add((IEnumerable<RoleVoiceSetting>)other.roleVoices_);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				roleVoices_.AddEntriesFrom(ref input, _repeated_roleVoices_codec);
			}
		}
	}
}
