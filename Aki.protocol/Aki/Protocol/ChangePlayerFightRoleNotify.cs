using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ChangePlayerFightRoleNotify)]
public sealed class ChangePlayerFightRoleNotify : IMessage<ChangePlayerFightRoleNotify>, IMessage, IEquatable<ChangePlayerFightRoleNotify>, IDeepCloneable<ChangePlayerFightRoleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 14;

	private int playerId_;

	public const int FightRoleInfosFieldNumber = 1;

	private static readonly FieldCodec<FightRoleInformation> _repeated_fightRoleInfos_codec = FieldCodec.ForMessage<FightRoleInformation>(10u, FightRoleInformation.Parser);

	private readonly RepeatedField<FightRoleInformation> fightRoleInfos_ = new RepeatedField<FightRoleInformation>();

	public const int IsPhantomFieldNumber = 15;

	private bool isPhantom_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FightRoleInformation> FightRoleInfos => fightRoleInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsPhantom
	{
		get
		{
			return isPhantom_;
		}
		set
		{
			isPhantom_ = value;
		}
	}

	public static ChangePlayerFightRoleNotify Create()
	{
		return new ChangePlayerFightRoleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangePlayerFightRoleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangePlayerFightRoleNotify(ChangePlayerFightRoleNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		fightRoleInfos_ = other.fightRoleInfos_.Clone();
		isPhantom_ = other.isPhantom_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangePlayerFightRoleNotify Clone()
	{
		return new ChangePlayerFightRoleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChangePlayerFightRoleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChangePlayerFightRoleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (!fightRoleInfos_.Equals(other.fightRoleInfos_))
		{
			return false;
		}
		if (IsPhantom != other.IsPhantom)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		num ^= ((object)fightRoleInfos_).GetHashCode();
		if (IsPhantom)
		{
			num ^= IsPhantom.GetHashCode();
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
		fightRoleInfos_.WriteTo(ref output, _repeated_fightRoleInfos_codec);
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(PlayerId);
		}
		if (IsPhantom)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(IsPhantom);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		num += fightRoleInfos_.CalculateSize(_repeated_fightRoleInfos_codec);
		if (IsPhantom)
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
	public void MergeFrom(ChangePlayerFightRoleNotify other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			fightRoleInfos_.Add((IEnumerable<FightRoleInformation>)other.fightRoleInfos_);
			if (other.IsPhantom)
			{
				IsPhantom = other.IsPhantom;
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
			case 10u:
				fightRoleInfos_.AddEntriesFrom(ref input, _repeated_fightRoleInfos_codec);
				break;
			case 112u:
				PlayerId = input.ReadInt32();
				break;
			case 120u:
				IsPhantom = input.ReadBool();
				break;
			}
		}
	}
}
