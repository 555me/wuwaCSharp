using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleTowerAttributeQueryRequest)]
public sealed class RoleTowerAttributeQueryRequest : IMessage<RoleTowerAttributeQueryRequest>, IMessage, IEquatable<RoleTowerAttributeQueryRequest>, IDeepCloneable<RoleTowerAttributeQueryRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 4;

	private int challengeId_;

	public const int RoleIdsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_roleIds_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> roleIds_ = new RepeatedField<int>();

	public const int UseInitInstDataFieldNumber = 10;

	private bool useInitInstData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChallengeId
	{
		get
		{
			return challengeId_;
		}
		set
		{
			challengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleIds => roleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseInitInstData
	{
		get
		{
			return useInitInstData_;
		}
		set
		{
			useInitInstData_ = value;
		}
	}

	public static RoleTowerAttributeQueryRequest Create()
	{
		return new RoleTowerAttributeQueryRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerAttributeQueryRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerAttributeQueryRequest(RoleTowerAttributeQueryRequest other)
		: this()
	{
		challengeId_ = other.challengeId_;
		roleIds_ = other.roleIds_.Clone();
		useInitInstData_ = other.useInitInstData_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerAttributeQueryRequest Clone()
	{
		return new RoleTowerAttributeQueryRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerAttributeQueryRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerAttributeQueryRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (!roleIds_.Equals(other.roleIds_))
		{
			return false;
		}
		if (UseInitInstData != other.UseInitInstData)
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
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		num ^= ((object)roleIds_).GetHashCode();
		if (UseInitInstData)
		{
			num ^= UseInitInstData.GetHashCode();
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
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ChallengeId);
		}
		if (UseInitInstData)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(UseInitInstData);
		}
		roleIds_.WriteTo(ref output, _repeated_roleIds_codec);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		num += roleIds_.CalculateSize(_repeated_roleIds_codec);
		if (UseInitInstData)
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
	public void MergeFrom(RoleTowerAttributeQueryRequest other)
	{
		if (other != null)
		{
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			roleIds_.Add((IEnumerable<int>)other.roleIds_);
			if (other.UseInitInstData)
			{
				UseInitInstData = other.UseInitInstData;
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
			case 32u:
				ChallengeId = input.ReadInt32();
				break;
			case 80u:
				UseInitInstData = input.ReadBool();
				break;
			case 112u:
			case 114u:
				roleIds_.AddEntriesFrom(ref input, _repeated_roleIds_codec);
				break;
			}
		}
	}
}
