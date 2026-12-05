using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LevelPlayStateMsg : IMessage<LevelPlayStateMsg>, IMessage, IEquatable<LevelPlayStateMsg>, IDeepCloneable<LevelPlayStateMsg>, IBufferMessage
{
	private static readonly MessageParser<LevelPlayStateMsg> _parser = new MessageParser<LevelPlayStateMsg>((Func<LevelPlayStateMsg>)(() => new LevelPlayStateMsg()));

	private UnknownFieldSet _unknownFields;

	public const int LevelPlayEntityIdFieldNumber = 1;

	private int levelPlayEntityId_;

	public const int ExploratoryTypeFieldNumber = 2;

	private int exploratoryType_;

	public const int StateTypeFieldNumber = 3;

	private int stateType_;

	public const int CompleteNumberFieldNumber = 4;

	private int completeNumber_;

	public const int IsHideFieldNumber = 5;

	private bool isHide_;

	public const int HideGroupInfoFieldNumber = 6;

	private string hideGroupInfo_ = "";

	public const int IsUnlockFieldNumber = 7;

	private bool isUnlock_;

	public const int LevelPlayMarkUnlockFieldNumber = 8;

	private bool levelPlayMarkUnlock_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LevelPlayStateMsg> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelPlayEntityId
	{
		get
		{
			return levelPlayEntityId_;
		}
		set
		{
			levelPlayEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExploratoryType
	{
		get
		{
			return exploratoryType_;
		}
		set
		{
			exploratoryType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StateType
	{
		get
		{
			return stateType_;
		}
		set
		{
			stateType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CompleteNumber
	{
		get
		{
			return completeNumber_;
		}
		set
		{
			completeNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsHide
	{
		get
		{
			return isHide_;
		}
		set
		{
			isHide_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string HideGroupInfo
	{
		get
		{
			return hideGroupInfo_;
		}
		set
		{
			hideGroupInfo_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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
	public bool LevelPlayMarkUnlock
	{
		get
		{
			return levelPlayMarkUnlock_;
		}
		set
		{
			levelPlayMarkUnlock_ = value;
		}
	}

	public static LevelPlayStateMsg Create()
	{
		return new LevelPlayStateMsg();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayStateMsg()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayStateMsg(LevelPlayStateMsg other)
		: this()
	{
		levelPlayEntityId_ = other.levelPlayEntityId_;
		exploratoryType_ = other.exploratoryType_;
		stateType_ = other.stateType_;
		completeNumber_ = other.completeNumber_;
		isHide_ = other.isHide_;
		hideGroupInfo_ = other.hideGroupInfo_;
		isUnlock_ = other.isUnlock_;
		levelPlayMarkUnlock_ = other.levelPlayMarkUnlock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayStateMsg Clone()
	{
		return new LevelPlayStateMsg(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LevelPlayStateMsg);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LevelPlayStateMsg other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelPlayEntityId != other.LevelPlayEntityId)
		{
			return false;
		}
		if (ExploratoryType != other.ExploratoryType)
		{
			return false;
		}
		if (StateType != other.StateType)
		{
			return false;
		}
		if (CompleteNumber != other.CompleteNumber)
		{
			return false;
		}
		if (IsHide != other.IsHide)
		{
			return false;
		}
		if (HideGroupInfo != other.HideGroupInfo)
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		if (LevelPlayMarkUnlock != other.LevelPlayMarkUnlock)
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
		if (LevelPlayEntityId != 0)
		{
			num ^= LevelPlayEntityId.GetHashCode();
		}
		if (ExploratoryType != 0)
		{
			num ^= ExploratoryType.GetHashCode();
		}
		if (StateType != 0)
		{
			num ^= StateType.GetHashCode();
		}
		if (CompleteNumber != 0)
		{
			num ^= CompleteNumber.GetHashCode();
		}
		if (IsHide)
		{
			num ^= IsHide.GetHashCode();
		}
		if (HideGroupInfo.Length != 0)
		{
			num ^= HideGroupInfo.GetHashCode();
		}
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		if (LevelPlayMarkUnlock)
		{
			num ^= LevelPlayMarkUnlock.GetHashCode();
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
		if (LevelPlayEntityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelPlayEntityId);
		}
		if (ExploratoryType != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ExploratoryType);
		}
		if (StateType != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(StateType);
		}
		if (CompleteNumber != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CompleteNumber);
		}
		if (IsHide)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsHide);
		}
		if (HideGroupInfo.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(HideGroupInfo);
		}
		if (IsUnlock)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsUnlock);
		}
		if (LevelPlayMarkUnlock)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(LevelPlayMarkUnlock);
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
		if (LevelPlayEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelPlayEntityId);
		}
		if (ExploratoryType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExploratoryType);
		}
		if (StateType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StateType);
		}
		if (CompleteNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteNumber);
		}
		if (IsHide)
		{
			num += 2;
		}
		if (HideGroupInfo.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HideGroupInfo);
		}
		if (IsUnlock)
		{
			num += 2;
		}
		if (LevelPlayMarkUnlock)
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
	public void MergeFrom(LevelPlayStateMsg other)
	{
		if (other != null)
		{
			if (other.LevelPlayEntityId != 0)
			{
				LevelPlayEntityId = other.LevelPlayEntityId;
			}
			if (other.ExploratoryType != 0)
			{
				ExploratoryType = other.ExploratoryType;
			}
			if (other.StateType != 0)
			{
				StateType = other.StateType;
			}
			if (other.CompleteNumber != 0)
			{
				CompleteNumber = other.CompleteNumber;
			}
			if (other.IsHide)
			{
				IsHide = other.IsHide;
			}
			if (other.HideGroupInfo.Length != 0)
			{
				HideGroupInfo = other.HideGroupInfo;
			}
			if (other.IsUnlock)
			{
				IsUnlock = other.IsUnlock;
			}
			if (other.LevelPlayMarkUnlock)
			{
				LevelPlayMarkUnlock = other.LevelPlayMarkUnlock;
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
				LevelPlayEntityId = input.ReadInt32();
				break;
			case 16u:
				ExploratoryType = input.ReadInt32();
				break;
			case 24u:
				StateType = input.ReadInt32();
				break;
			case 32u:
				CompleteNumber = input.ReadInt32();
				break;
			case 40u:
				IsHide = input.ReadBool();
				break;
			case 50u:
				HideGroupInfo = input.ReadString();
				break;
			case 56u:
				IsUnlock = input.ReadBool();
				break;
			case 64u:
				LevelPlayMarkUnlock = input.ReadBool();
				break;
			}
		}
	}
}
