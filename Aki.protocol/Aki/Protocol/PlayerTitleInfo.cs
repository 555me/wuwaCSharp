using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PlayerTitleInfo : IMessage<PlayerTitleInfo>, IMessage, IEquatable<PlayerTitleInfo>, IDeepCloneable<PlayerTitleInfo>, IBufferMessage
{
	private static readonly MessageParser<PlayerTitleInfo> _parser = new MessageParser<PlayerTitleInfo>((Func<PlayerTitleInfo>)(() => new PlayerTitleInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PlayerTitleIdFieldNumber = 1;

	private int playerTitleId_;

	public const int IsUnlockFieldNumber = 2;

	private bool isUnlock_;

	public const int UnlockTimeFieldNumber = 3;

	private long unlockTime_;

	public const int ExtraInfoFieldNumber = 4;

	private int extraInfo_;

	public const int ConditionTaskFieldNumber = 5;

	private ConditionTask conditionTask_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PlayerTitleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerTitleId
	{
		get
		{
			return playerTitleId_;
		}
		set
		{
			playerTitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUnlock
	{
		get
		{
			return isUnlock_;
		}
		set
		{
			isUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UnlockTime
	{
		get
		{
			return unlockTime_;
		}
		set
		{
			unlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExtraInfo
	{
		get
		{
			return extraInfo_;
		}
		set
		{
			extraInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionTask ConditionTask
	{
		get
		{
			return conditionTask_;
		}
		set
		{
			conditionTask_ = value;
		}
	}

	public static PlayerTitleInfo Create()
	{
		return new PlayerTitleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerTitleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerTitleInfo(PlayerTitleInfo other)
		: this()
	{
		playerTitleId_ = other.playerTitleId_;
		isUnlock_ = other.isUnlock_;
		unlockTime_ = other.unlockTime_;
		extraInfo_ = other.extraInfo_;
		conditionTask_ = ((other.conditionTask_ != null) ? other.conditionTask_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerTitleInfo Clone()
	{
		return new PlayerTitleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerTitleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerTitleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerTitleId != other.PlayerTitleId)
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (ExtraInfo != other.ExtraInfo)
		{
			return false;
		}
		if (!object.Equals(ConditionTask, other.ConditionTask))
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
		if (PlayerTitleId != 0)
		{
			num ^= PlayerTitleId.GetHashCode();
		}
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (ExtraInfo != 0)
		{
			num ^= ExtraInfo.GetHashCode();
		}
		if (conditionTask_ != null)
		{
			num ^= ConditionTask.GetHashCode();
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
		if (PlayerTitleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PlayerTitleId);
		}
		if (IsUnlock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsUnlock);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(UnlockTime);
		}
		if (ExtraInfo != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ExtraInfo);
		}
		if (conditionTask_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)ConditionTask);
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
		if (PlayerTitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerTitleId);
		}
		if (IsUnlock)
		{
			num += 2;
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (ExtraInfo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraInfo);
		}
		if (conditionTask_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ConditionTask);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerTitleInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PlayerTitleId != 0)
		{
			PlayerTitleId = other.PlayerTitleId;
		}
		if (other.IsUnlock)
		{
			IsUnlock = other.IsUnlock;
		}
		if (other.UnlockTime != 0L)
		{
			UnlockTime = other.UnlockTime;
		}
		if (other.ExtraInfo != 0)
		{
			ExtraInfo = other.ExtraInfo;
		}
		if (other.conditionTask_ != null)
		{
			if (conditionTask_ == null)
			{
				ConditionTask = new ConditionTask();
			}
			ConditionTask.MergeFrom(other.ConditionTask);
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
				PlayerTitleId = input.ReadInt32();
				break;
			case 16u:
				IsUnlock = input.ReadBool();
				break;
			case 24u:
				UnlockTime = input.ReadInt64();
				break;
			case 32u:
				ExtraInfo = input.ReadInt32();
				break;
			case 42u:
				if (conditionTask_ == null)
				{
					ConditionTask = new ConditionTask();
				}
				input.ReadMessage((IMessage)(object)ConditionTask);
				break;
			}
		}
	}
}
