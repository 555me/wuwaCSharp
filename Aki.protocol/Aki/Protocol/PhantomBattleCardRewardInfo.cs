using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleCardRewardInfo : IMessage<PhantomBattleCardRewardInfo>, IMessage, IEquatable<PhantomBattleCardRewardInfo>, IDeepCloneable<PhantomBattleCardRewardInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleCardRewardInfo> _parser = new MessageParser<PhantomBattleCardRewardInfo>((Func<PhantomBattleCardRewardInfo>)(() => new PhantomBattleCardRewardInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleCardRewardIdFieldNumber = 1;

	private int phantomBattleCardRewardId_;

	public const int UnlockNumFieldNumber = 2;

	private int unlockNum_;

	public const int IsRewardedFieldNumber = 3;

	private bool isRewarded_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleCardRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomBattleCardRewardId
	{
		get
		{
			return phantomBattleCardRewardId_;
		}
		set
		{
			phantomBattleCardRewardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnlockNum
	{
		get
		{
			return unlockNum_;
		}
		set
		{
			unlockNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsRewarded
	{
		get
		{
			return isRewarded_;
		}
		set
		{
			isRewarded_ = value;
		}
	}

	public static PhantomBattleCardRewardInfo Create()
	{
		return new PhantomBattleCardRewardInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardRewardInfo(PhantomBattleCardRewardInfo other)
		: this()
	{
		phantomBattleCardRewardId_ = other.phantomBattleCardRewardId_;
		unlockNum_ = other.unlockNum_;
		isRewarded_ = other.isRewarded_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardRewardInfo Clone()
	{
		return new PhantomBattleCardRewardInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCardRewardInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCardRewardInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PhantomBattleCardRewardId != other.PhantomBattleCardRewardId)
		{
			return false;
		}
		if (UnlockNum != other.UnlockNum)
		{
			return false;
		}
		if (IsRewarded != other.IsRewarded)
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
		if (PhantomBattleCardRewardId != 0)
		{
			num ^= PhantomBattleCardRewardId.GetHashCode();
		}
		if (UnlockNum != 0)
		{
			num ^= UnlockNum.GetHashCode();
		}
		if (IsRewarded)
		{
			num ^= IsRewarded.GetHashCode();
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
		if (PhantomBattleCardRewardId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PhantomBattleCardRewardId);
		}
		if (UnlockNum != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(UnlockNum);
		}
		if (IsRewarded)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsRewarded);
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
		if (PhantomBattleCardRewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomBattleCardRewardId);
		}
		if (UnlockNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockNum);
		}
		if (IsRewarded)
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
	public void MergeFrom(PhantomBattleCardRewardInfo other)
	{
		if (other != null)
		{
			if (other.PhantomBattleCardRewardId != 0)
			{
				PhantomBattleCardRewardId = other.PhantomBattleCardRewardId;
			}
			if (other.UnlockNum != 0)
			{
				UnlockNum = other.UnlockNum;
			}
			if (other.IsRewarded)
			{
				IsRewarded = other.IsRewarded;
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
				PhantomBattleCardRewardId = input.ReadInt32();
				break;
			case 16u:
				UnlockNum = input.ReadInt32();
				break;
			case 24u:
				IsRewarded = input.ReadBool();
				break;
			}
		}
	}
}
