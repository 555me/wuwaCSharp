using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoguelikeStartRequest)]
public sealed class RoguelikeStartRequest : IMessage<RoguelikeStartRequest>, IMessage, IEquatable<RoguelikeStartRequest>, IDeepCloneable<RoguelikeStartRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ContinueLastProgressFieldNumber = 14;

	private bool continueLastProgress_;

	public const int InstIdFieldNumber = 12;

	private int instId_;

	public const int RoleIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_roleIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> roleIds_ = new RepeatedField<int>();

	public const int SeasonIdFieldNumber = 13;

	private int seasonId_;

	public const int SelectHotEntryGroupIdFieldNumber = 3;

	private int selectHotEntryGroupId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ContinueLastProgress
	{
		get
		{
			return continueLastProgress_;
		}
		set
		{
			continueLastProgress_ = value;
		}
	}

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
	public RepeatedField<int> RoleIds => roleIds_;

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
	public int SelectHotEntryGroupId
	{
		get
		{
			return selectHotEntryGroupId_;
		}
		set
		{
			selectHotEntryGroupId_ = value;
		}
	}

	public static RoguelikeStartRequest Create()
	{
		return new RoguelikeStartRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeStartRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeStartRequest(RoguelikeStartRequest other)
		: this()
	{
		continueLastProgress_ = other.continueLastProgress_;
		instId_ = other.instId_;
		roleIds_ = other.roleIds_.Clone();
		seasonId_ = other.seasonId_;
		selectHotEntryGroupId_ = other.selectHotEntryGroupId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeStartRequest Clone()
	{
		return new RoguelikeStartRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeStartRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeStartRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ContinueLastProgress != other.ContinueLastProgress)
		{
			return false;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (!roleIds_.Equals(other.roleIds_))
		{
			return false;
		}
		if (SeasonId != other.SeasonId)
		{
			return false;
		}
		if (SelectHotEntryGroupId != other.SelectHotEntryGroupId)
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
		if (ContinueLastProgress)
		{
			num ^= ContinueLastProgress.GetHashCode();
		}
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		num ^= ((object)roleIds_).GetHashCode();
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (SelectHotEntryGroupId != 0)
		{
			num ^= SelectHotEntryGroupId.GetHashCode();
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
		if (SelectHotEntryGroupId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SelectHotEntryGroupId);
		}
		roleIds_.WriteTo(ref output, _repeated_roleIds_codec);
		if (InstId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(InstId);
		}
		if (SeasonId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(SeasonId);
		}
		if (ContinueLastProgress)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(ContinueLastProgress);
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
		if (ContinueLastProgress)
		{
			num += 2;
		}
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		num += roleIds_.CalculateSize(_repeated_roleIds_codec);
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (SelectHotEntryGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectHotEntryGroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeStartRequest other)
	{
		if (other != null)
		{
			if (other.ContinueLastProgress)
			{
				ContinueLastProgress = other.ContinueLastProgress;
			}
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			roleIds_.Add((IEnumerable<int>)other.roleIds_);
			if (other.SeasonId != 0)
			{
				SeasonId = other.SeasonId;
			}
			if (other.SelectHotEntryGroupId != 0)
			{
				SelectHotEntryGroupId = other.SelectHotEntryGroupId;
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
				SelectHotEntryGroupId = input.ReadInt32();
				break;
			case 80u:
			case 82u:
				roleIds_.AddEntriesFrom(ref input, _repeated_roleIds_codec);
				break;
			case 96u:
				InstId = input.ReadInt32();
				break;
			case 104u:
				SeasonId = input.ReadInt32();
				break;
			case 112u:
				ContinueLastProgress = input.ReadBool();
				break;
			}
		}
	}
}
