using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoguelikeTrialRoleInfoRequest)]
public sealed class RoguelikeTrialRoleInfoRequest : IMessage<RoguelikeTrialRoleInfoRequest>, IMessage, IEquatable<RoguelikeTrialRoleInfoRequest>, IDeepCloneable<RoguelikeTrialRoleInfoRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 12;

	private int seasonId_;

	public const int TrialRoleIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_trialRoleIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> trialRoleIds_ = new RepeatedField<int>();

	public const int InstIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_instIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> instIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SeasonId
	{
		get
		{
			return seasonId_;
		}
		set
		{
			seasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TrialRoleIds => trialRoleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> InstIds => instIds_;

	public static RoguelikeTrialRoleInfoRequest Create()
	{
		return new RoguelikeTrialRoleInfoRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeTrialRoleInfoRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeTrialRoleInfoRequest(RoguelikeTrialRoleInfoRequest other)
		: this()
	{
		seasonId_ = other.seasonId_;
		trialRoleIds_ = other.trialRoleIds_.Clone();
		instIds_ = other.instIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeTrialRoleInfoRequest Clone()
	{
		return new RoguelikeTrialRoleInfoRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeTrialRoleInfoRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeTrialRoleInfoRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SeasonId != other.SeasonId)
		{
			return false;
		}
		if (!trialRoleIds_.Equals(other.trialRoleIds_))
		{
			return false;
		}
		if (!instIds_.Equals(other.instIds_))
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
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		num ^= ((object)trialRoleIds_).GetHashCode();
		num ^= ((object)instIds_).GetHashCode();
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
		trialRoleIds_.WriteTo(ref output, _repeated_trialRoleIds_codec);
		instIds_.WriteTo(ref output, _repeated_instIds_codec);
		if (SeasonId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(SeasonId);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		num += trialRoleIds_.CalculateSize(_repeated_trialRoleIds_codec);
		num += instIds_.CalculateSize(_repeated_instIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeTrialRoleInfoRequest other)
	{
		if (other != null)
		{
			if (other.SeasonId != 0)
			{
				SeasonId = other.SeasonId;
			}
			trialRoleIds_.Add((IEnumerable<int>)other.trialRoleIds_);
			instIds_.Add((IEnumerable<int>)other.instIds_);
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
			case 56u:
			case 58u:
				trialRoleIds_.AddEntriesFrom(ref input, _repeated_trialRoleIds_codec);
				break;
			case 72u:
			case 74u:
				instIds_.AddEntriesFrom(ref input, _repeated_instIds_codec);
				break;
			case 96u:
				SeasonId = input.ReadInt32();
				break;
			}
		}
	}
}
