using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PublicAbyssInfo : IMessage<PublicAbyssInfo>, IMessage, IEquatable<PublicAbyssInfo>, IDeepCloneable<PublicAbyssInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeInfoFieldNumber = 1;

	private static readonly FieldCodec<AbyssChallengeInfo> _repeated_challengeInfo_codec = FieldCodec.ForMessage<AbyssChallengeInfo>(10u, AbyssChallengeInfo.Parser);

	private readonly RepeatedField<AbyssChallengeInfo> challengeInfo_ = new RepeatedField<AbyssChallengeInfo>();

	public const int PlayerIdFieldNumber = 3;

	private int playerId_;

	public const int NameFieldNumber = 4;

	private string name_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssChallengeInfo> ChallengeInfo => challengeInfo_;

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
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static PublicAbyssInfo Create()
	{
		return new PublicAbyssInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicAbyssInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicAbyssInfo(PublicAbyssInfo other)
		: this()
	{
		challengeInfo_ = other.challengeInfo_.Clone();
		playerId_ = other.playerId_;
		name_ = other.name_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicAbyssInfo Clone()
	{
		return new PublicAbyssInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PublicAbyssInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PublicAbyssInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!challengeInfo_.Equals(other.challengeInfo_))
		{
			return false;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (Name != other.Name)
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
		num ^= ((object)challengeInfo_).GetHashCode();
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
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
		challengeInfo_.WriteTo(ref output, _repeated_challengeInfo_codec);
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PlayerId);
		}
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(Name);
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
		num += challengeInfo_.CalculateSize(_repeated_challengeInfo_codec);
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PublicAbyssInfo other)
	{
		if (other != null)
		{
			challengeInfo_.Add((IEnumerable<AbyssChallengeInfo>)other.challengeInfo_);
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.Name.Length != 0)
			{
				Name = other.Name;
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
				challengeInfo_.AddEntriesFrom(ref input, _repeated_challengeInfo_codec);
				break;
			case 24u:
				PlayerId = input.ReadInt32();
				break;
			case 34u:
				Name = input.ReadString();
				break;
			}
		}
	}
}
