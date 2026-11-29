using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleRoleInfo : IMessage<PhantomBattleRoleInfo>, IMessage, IEquatable<PhantomBattleRoleInfo>, IDeepCloneable<PhantomBattleRoleInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleRoleInfo> _parser = new MessageParser<PhantomBattleRoleInfo>((Func<PhantomBattleRoleInfo>)(() => new PhantomBattleRoleInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleRoleIdFieldNumber = 1;

	private int phantomBattleRoleId_;

	public const int IsUnlockFieldNumber = 2;

	private bool isUnlock_;

	public const int IsRewardedFieldNumber = 3;

	private bool isRewarded_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleRoleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomBattleRoleId
	{
		get
		{
			return phantomBattleRoleId_;
		}
		set
		{
			phantomBattleRoleId_ = value;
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

	public static PhantomBattleRoleInfo Create()
	{
		return new PhantomBattleRoleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleRoleInfo(PhantomBattleRoleInfo other)
		: this()
	{
		phantomBattleRoleId_ = other.phantomBattleRoleId_;
		isUnlock_ = other.isUnlock_;
		isRewarded_ = other.isRewarded_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleRoleInfo Clone()
	{
		return new PhantomBattleRoleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleRoleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleRoleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PhantomBattleRoleId != other.PhantomBattleRoleId)
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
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
		if (PhantomBattleRoleId != 0)
		{
			num ^= PhantomBattleRoleId.GetHashCode();
		}
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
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
		if (PhantomBattleRoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PhantomBattleRoleId);
		}
		if (IsUnlock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsUnlock);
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
		if (PhantomBattleRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomBattleRoleId);
		}
		if (IsUnlock)
		{
			num += 2;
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
	public void MergeFrom(PhantomBattleRoleInfo other)
	{
		if (other != null)
		{
			if (other.PhantomBattleRoleId != 0)
			{
				PhantomBattleRoleId = other.PhantomBattleRoleId;
			}
			if (other.IsUnlock)
			{
				IsUnlock = other.IsUnlock;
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
				PhantomBattleRoleId = input.ReadInt32();
				break;
			case 16u:
				IsUnlock = input.ReadBool();
				break;
			case 24u:
				IsRewarded = input.ReadBool();
				break;
			}
		}
	}
}
