using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OneFishCage : IMessage<OneFishCage>, IMessage, IEquatable<OneFishCage>, IDeepCloneable<OneFishCage>, IBufferMessage
{
	private static readonly MessageParser<OneFishCage> _parser = new MessageParser<OneFishCage>((Func<OneFishCage>)(() => new OneFishCage()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 5;

	private int id_;

	public const int EntityConfigIdFieldNumber = 1;

	private int entityConfigId_;

	public const int MaxCountFieldNumber = 2;

	private int maxCount_;

	public const int ItemsFieldNumber = 3;

	private static readonly FieldCodec<FishingItemInfo> _repeated_items_codec = FieldCodec.ForMessage<FishingItemInfo>(26u, FishingItemInfo.Parser);

	private readonly RepeatedField<FishingItemInfo> items_ = new RepeatedField<FishingItemInfo>();

	public const int LastUpdateTimeFieldNumber = 4;

	private long lastUpdateTime_;

	public const int NextUpdateTimeFieldNumber = 6;

	private long nextUpdateTime_;

	public const int RefreshTimeFieldNumber = 7;

	private int refreshTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OneFishCage> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityConfigId
	{
		get
		{
			return entityConfigId_;
		}
		set
		{
			entityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxCount
	{
		get
		{
			return maxCount_;
		}
		set
		{
			maxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FishingItemInfo> Items => items_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LastUpdateTime
	{
		get
		{
			return lastUpdateTime_;
		}
		set
		{
			lastUpdateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NextUpdateTime
	{
		get
		{
			return nextUpdateTime_;
		}
		set
		{
			nextUpdateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RefreshTime
	{
		get
		{
			return refreshTime_;
		}
		set
		{
			refreshTime_ = value;
		}
	}

	public static OneFishCage Create()
	{
		return new OneFishCage();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneFishCage()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneFishCage(OneFishCage other)
		: this()
	{
		id_ = other.id_;
		entityConfigId_ = other.entityConfigId_;
		maxCount_ = other.maxCount_;
		items_ = other.items_.Clone();
		lastUpdateTime_ = other.lastUpdateTime_;
		nextUpdateTime_ = other.nextUpdateTime_;
		refreshTime_ = other.refreshTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneFishCage Clone()
	{
		return new OneFishCage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OneFishCage);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OneFishCage other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (EntityConfigId != other.EntityConfigId)
		{
			return false;
		}
		if (MaxCount != other.MaxCount)
		{
			return false;
		}
		if (!items_.Equals(other.items_))
		{
			return false;
		}
		if (LastUpdateTime != other.LastUpdateTime)
		{
			return false;
		}
		if (NextUpdateTime != other.NextUpdateTime)
		{
			return false;
		}
		if (RefreshTime != other.RefreshTime)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (EntityConfigId != 0)
		{
			num ^= EntityConfigId.GetHashCode();
		}
		if (MaxCount != 0)
		{
			num ^= MaxCount.GetHashCode();
		}
		num ^= ((object)items_).GetHashCode();
		if (LastUpdateTime != 0L)
		{
			num ^= LastUpdateTime.GetHashCode();
		}
		if (NextUpdateTime != 0L)
		{
			num ^= NextUpdateTime.GetHashCode();
		}
		if (RefreshTime != 0)
		{
			num ^= RefreshTime.GetHashCode();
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
		if (EntityConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(EntityConfigId);
		}
		if (MaxCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MaxCount);
		}
		items_.WriteTo(ref output, _repeated_items_codec);
		if (LastUpdateTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(LastUpdateTime);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Id);
		}
		if (NextUpdateTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(NextUpdateTime);
		}
		if (RefreshTime != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(RefreshTime);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (EntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityConfigId);
		}
		if (MaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxCount);
		}
		num += items_.CalculateSize(_repeated_items_codec);
		if (LastUpdateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastUpdateTime);
		}
		if (NextUpdateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextUpdateTime);
		}
		if (RefreshTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OneFishCage other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.EntityConfigId != 0)
			{
				EntityConfigId = other.EntityConfigId;
			}
			if (other.MaxCount != 0)
			{
				MaxCount = other.MaxCount;
			}
			items_.Add((IEnumerable<FishingItemInfo>)other.items_);
			if (other.LastUpdateTime != 0L)
			{
				LastUpdateTime = other.LastUpdateTime;
			}
			if (other.NextUpdateTime != 0L)
			{
				NextUpdateTime = other.NextUpdateTime;
			}
			if (other.RefreshTime != 0)
			{
				RefreshTime = other.RefreshTime;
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
			case 8u:
				EntityConfigId = input.ReadInt32();
				break;
			case 16u:
				MaxCount = input.ReadInt32();
				break;
			case 26u:
				items_.AddEntriesFrom(ref input, _repeated_items_codec);
				break;
			case 32u:
				LastUpdateTime = input.ReadInt64();
				break;
			case 40u:
				Id = input.ReadInt32();
				break;
			case 48u:
				NextUpdateTime = input.ReadInt64();
				break;
			case 56u:
				RefreshTime = input.ReadInt32();
				break;
			}
		}
	}
}
