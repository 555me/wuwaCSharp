using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueInstRoleData : IMessage<RogueInstRoleData>, IMessage, IEquatable<RogueInstRoleData>, IDeepCloneable<RogueInstRoleData>, IBufferMessage
{
	private static readonly MessageParser<RogueInstRoleData> _parser = new MessageParser<RogueInstRoleData>((Func<RogueInstRoleData>)(() => new RogueInstRoleData()));

	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 1;

	private int instId_;

	public const int ValidTrialRoleIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_validTrialRoleIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> validTrialRoleIds_ = new RepeatedField<int>();

	public const int RoleIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_roleIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> roleIds_ = new RepeatedField<int>();

	public const int LockRoleIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_lockRoleIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> lockRoleIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueInstRoleData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ValidTrialRoleIds => validTrialRoleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleIds => roleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LockRoleIds => lockRoleIds_;

	public static RogueInstRoleData Create()
	{
		return new RogueInstRoleData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueInstRoleData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueInstRoleData(RogueInstRoleData other)
		: this()
	{
		instId_ = other.instId_;
		validTrialRoleIds_ = other.validTrialRoleIds_.Clone();
		roleIds_ = other.roleIds_.Clone();
		lockRoleIds_ = other.lockRoleIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueInstRoleData Clone()
	{
		return new RogueInstRoleData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueInstRoleData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueInstRoleData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (!validTrialRoleIds_.Equals(other.validTrialRoleIds_))
		{
			return false;
		}
		if (!roleIds_.Equals(other.roleIds_))
		{
			return false;
		}
		if (!lockRoleIds_.Equals(other.lockRoleIds_))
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		num ^= ((object)validTrialRoleIds_).GetHashCode();
		num ^= ((object)roleIds_).GetHashCode();
		num ^= ((object)lockRoleIds_).GetHashCode();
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(InstId);
		}
		validTrialRoleIds_.WriteTo(ref output, _repeated_validTrialRoleIds_codec);
		roleIds_.WriteTo(ref output, _repeated_roleIds_codec);
		lockRoleIds_.WriteTo(ref output, _repeated_lockRoleIds_codec);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		num += validTrialRoleIds_.CalculateSize(_repeated_validTrialRoleIds_codec);
		num += roleIds_.CalculateSize(_repeated_roleIds_codec);
		num += lockRoleIds_.CalculateSize(_repeated_lockRoleIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueInstRoleData other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			validTrialRoleIds_.Add((IEnumerable<int>)other.validTrialRoleIds_);
			roleIds_.Add((IEnumerable<int>)other.roleIds_);
			lockRoleIds_.Add((IEnumerable<int>)other.lockRoleIds_);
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
				InstId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				validTrialRoleIds_.AddEntriesFrom(ref input, _repeated_validTrialRoleIds_codec);
				break;
			case 24u:
			case 26u:
				roleIds_.AddEntriesFrom(ref input, _repeated_roleIds_codec);
				break;
			case 32u:
			case 34u:
				lockRoleIds_.AddEntriesFrom(ref input, _repeated_lockRoleIds_codec);
				break;
			}
		}
	}
}
