using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueArchiveInfo : IMessage<RogueArchiveInfo>, IMessage, IEquatable<RogueArchiveInfo>, IDeepCloneable<RogueArchiveInfo>, IBufferMessage
{
	private static readonly MessageParser<RogueArchiveInfo> _parser = new MessageParser<RogueArchiveInfo>((Func<RogueArchiveInfo>)(() => new RogueArchiveInfo()));

	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int slotId_;

	public const int HasDataFieldNumber = 2;

	private bool hasData_;

	public const int SaveTimeFieldNumber = 3;

	private long saveTime_;

	public const int InstIdFieldNumber = 4;

	private int instId_;

	public const int SeasonIdFieldNumber = 5;

	private int seasonId_;

	public const int RoleIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_roleIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> roleIds_ = new RepeatedField<int>();

	public const int AttributesFieldNumber = 7;

	private static readonly Codec<int, int> _map_attributes_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 58u);

	private readonly MapField<int, int> attributes_ = new MapField<int, int>();

	public const int RoguelikeInstInfoFieldNumber = 8;

	private RoguelikeInstInfo roguelikeInstInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueArchiveInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlotId
	{
		get
		{
			return slotId_;
		}
		set
		{
			slotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasData
	{
		get
		{
			return hasData_;
		}
		set
		{
			hasData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SaveTime
	{
		get
		{
			return saveTime_;
		}
		set
		{
			saveTime_ = value;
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
	public RepeatedField<int> RoleIds => roleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> Attributes => attributes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeInstInfo RoguelikeInstInfo
	{
		get
		{
			return roguelikeInstInfo_;
		}
		set
		{
			roguelikeInstInfo_ = value;
		}
	}

	public static RogueArchiveInfo Create()
	{
		return new RogueArchiveInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueArchiveInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueArchiveInfo(RogueArchiveInfo other)
		: this()
	{
		slotId_ = other.slotId_;
		hasData_ = other.hasData_;
		saveTime_ = other.saveTime_;
		instId_ = other.instId_;
		seasonId_ = other.seasonId_;
		roleIds_ = other.roleIds_.Clone();
		attributes_ = other.attributes_.Clone();
		roguelikeInstInfo_ = ((other.roguelikeInstInfo_ != null) ? other.roguelikeInstInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueArchiveInfo Clone()
	{
		return new RogueArchiveInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueArchiveInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueArchiveInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SlotId != other.SlotId)
		{
			return false;
		}
		if (HasData != other.HasData)
		{
			return false;
		}
		if (SaveTime != other.SaveTime)
		{
			return false;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (SeasonId != other.SeasonId)
		{
			return false;
		}
		if (!roleIds_.Equals(other.roleIds_))
		{
			return false;
		}
		if (!Attributes.Equals(other.Attributes))
		{
			return false;
		}
		if (!object.Equals(RoguelikeInstInfo, other.RoguelikeInstInfo))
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
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (HasData)
		{
			num ^= HasData.GetHashCode();
		}
		if (SaveTime != 0L)
		{
			num ^= SaveTime.GetHashCode();
		}
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		num ^= ((object)roleIds_).GetHashCode();
		num ^= ((object)Attributes).GetHashCode();
		if (roguelikeInstInfo_ != null)
		{
			num ^= RoguelikeInstInfo.GetHashCode();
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
		if (SlotId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SlotId);
		}
		if (HasData)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(HasData);
		}
		if (SaveTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(SaveTime);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(InstId);
		}
		if (SeasonId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(SeasonId);
		}
		roleIds_.WriteTo(ref output, _repeated_roleIds_codec);
		attributes_.WriteTo(ref output, _map_attributes_codec);
		if (roguelikeInstInfo_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)RoguelikeInstInfo);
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
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (HasData)
		{
			num += 2;
		}
		if (SaveTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SaveTime);
		}
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		num += roleIds_.CalculateSize(_repeated_roleIds_codec);
		num += attributes_.CalculateSize(_map_attributes_codec);
		if (roguelikeInstInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoguelikeInstInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueArchiveInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SlotId != 0)
		{
			SlotId = other.SlotId;
		}
		if (other.HasData)
		{
			HasData = other.HasData;
		}
		if (other.SaveTime != 0L)
		{
			SaveTime = other.SaveTime;
		}
		if (other.InstId != 0)
		{
			InstId = other.InstId;
		}
		if (other.SeasonId != 0)
		{
			SeasonId = other.SeasonId;
		}
		roleIds_.Add((IEnumerable<int>)other.roleIds_);
		attributes_.MergeFrom((IDictionary<int, int>)other.attributes_);
		if (other.roguelikeInstInfo_ != null)
		{
			if (roguelikeInstInfo_ == null)
			{
				RoguelikeInstInfo = new RoguelikeInstInfo();
			}
			RoguelikeInstInfo.MergeFrom(other.RoguelikeInstInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				SlotId = input.ReadInt32();
				break;
			case 16u:
				HasData = input.ReadBool();
				break;
			case 24u:
				SaveTime = input.ReadInt64();
				break;
			case 32u:
				InstId = input.ReadInt32();
				break;
			case 40u:
				SeasonId = input.ReadInt32();
				break;
			case 48u:
			case 50u:
				roleIds_.AddEntriesFrom(ref input, _repeated_roleIds_codec);
				break;
			case 58u:
				attributes_.AddEntriesFrom(ref input, _map_attributes_codec);
				break;
			case 66u:
				if (roguelikeInstInfo_ == null)
				{
					RoguelikeInstInfo = new RoguelikeInstInfo();
				}
				input.ReadMessage((IMessage)(object)RoguelikeInstInfo);
				break;
			}
		}
	}
}
