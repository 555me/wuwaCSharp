using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueInstExtraInfo : IMessage<RogueInstExtraInfo>, IMessage, IEquatable<RogueInstExtraInfo>, IDeepCloneable<RogueInstExtraInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int seasonId_;

	public const int RogueHotEntryInfosFieldNumber = 2;

	private static readonly FieldCodec<RogueHotEntryInfo> _repeated_rogueHotEntryInfos_codec = FieldCodec.ForMessage<RogueHotEntryInfo>(18u, RogueHotEntryInfo.Parser);

	private readonly RepeatedField<RogueHotEntryInfo> rogueHotEntryInfos_ = new RepeatedField<RogueHotEntryInfo>();

	public const int UnlockRoleIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unlockRoleIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unlockRoleIds_ = new RepeatedField<int>();

	public const int UnlockedPhantomIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_unlockedPhantomIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> unlockedPhantomIds_ = new RepeatedField<int>();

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
	public RepeatedField<RogueHotEntryInfo> RogueHotEntryInfos => rogueHotEntryInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockRoleIds => unlockRoleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockedPhantomIds => unlockedPhantomIds_;

	public static RogueInstExtraInfo Create()
	{
		return new RogueInstExtraInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueInstExtraInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueInstExtraInfo(RogueInstExtraInfo other)
		: this()
	{
		seasonId_ = other.seasonId_;
		rogueHotEntryInfos_ = other.rogueHotEntryInfos_.Clone();
		unlockRoleIds_ = other.unlockRoleIds_.Clone();
		unlockedPhantomIds_ = other.unlockedPhantomIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueInstExtraInfo Clone()
	{
		return new RogueInstExtraInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueInstExtraInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueInstExtraInfo other)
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
		if (!rogueHotEntryInfos_.Equals(other.rogueHotEntryInfos_))
		{
			return false;
		}
		if (!unlockRoleIds_.Equals(other.unlockRoleIds_))
		{
			return false;
		}
		if (!unlockedPhantomIds_.Equals(other.unlockedPhantomIds_))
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
		num ^= ((object)rogueHotEntryInfos_).GetHashCode();
		num ^= ((object)unlockRoleIds_).GetHashCode();
		num ^= ((object)unlockedPhantomIds_).GetHashCode();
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
		if (SeasonId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SeasonId);
		}
		rogueHotEntryInfos_.WriteTo(ref output, _repeated_rogueHotEntryInfos_codec);
		unlockRoleIds_.WriteTo(ref output, _repeated_unlockRoleIds_codec);
		unlockedPhantomIds_.WriteTo(ref output, _repeated_unlockedPhantomIds_codec);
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
		num += rogueHotEntryInfos_.CalculateSize(_repeated_rogueHotEntryInfos_codec);
		num += unlockRoleIds_.CalculateSize(_repeated_unlockRoleIds_codec);
		num += unlockedPhantomIds_.CalculateSize(_repeated_unlockedPhantomIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueInstExtraInfo other)
	{
		if (other != null)
		{
			if (other.SeasonId != 0)
			{
				SeasonId = other.SeasonId;
			}
			rogueHotEntryInfos_.Add((IEnumerable<RogueHotEntryInfo>)other.rogueHotEntryInfos_);
			unlockRoleIds_.Add((IEnumerable<int>)other.unlockRoleIds_);
			unlockedPhantomIds_.Add((IEnumerable<int>)other.unlockedPhantomIds_);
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
				SeasonId = input.ReadInt32();
				break;
			case 18u:
				rogueHotEntryInfos_.AddEntriesFrom(ref input, _repeated_rogueHotEntryInfos_codec);
				break;
			case 24u:
			case 26u:
				unlockRoleIds_.AddEntriesFrom(ref input, _repeated_unlockRoleIds_codec);
				break;
			case 32u:
			case 34u:
				unlockedPhantomIds_.AddEntriesFrom(ref input, _repeated_unlockedPhantomIds_codec);
				break;
			}
		}
	}
}
