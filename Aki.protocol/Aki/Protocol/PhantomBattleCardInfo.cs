using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleCardInfo : IMessage<PhantomBattleCardInfo>, IMessage, IEquatable<PhantomBattleCardInfo>, IDeepCloneable<PhantomBattleCardInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleCardInfo> _parser = new MessageParser<PhantomBattleCardInfo>((Func<PhantomBattleCardInfo>)(() => new PhantomBattleCardInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleCardIdFieldNumber = 1;

	private int phantomBattleCardId_;

	public const int IsUnlockFieldNumber = 2;

	private bool isUnlock_;

	public const int IsUnlockOutLookFieldNumber = 3;

	private bool isUnlockOutLook_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomBattleCardId
	{
		get
		{
			return phantomBattleCardId_;
		}
		set
		{
			phantomBattleCardId_ = value;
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
	public bool IsUnlockOutLook
	{
		get
		{
			return isUnlockOutLook_;
		}
		set
		{
			isUnlockOutLook_ = value;
		}
	}

	public static PhantomBattleCardInfo Create()
	{
		return new PhantomBattleCardInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardInfo(PhantomBattleCardInfo other)
		: this()
	{
		phantomBattleCardId_ = other.phantomBattleCardId_;
		isUnlock_ = other.isUnlock_;
		isUnlockOutLook_ = other.isUnlockOutLook_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardInfo Clone()
	{
		return new PhantomBattleCardInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCardInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCardInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PhantomBattleCardId != other.PhantomBattleCardId)
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		if (IsUnlockOutLook != other.IsUnlockOutLook)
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
		if (PhantomBattleCardId != 0)
		{
			num ^= PhantomBattleCardId.GetHashCode();
		}
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		if (IsUnlockOutLook)
		{
			num ^= IsUnlockOutLook.GetHashCode();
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
		if (PhantomBattleCardId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PhantomBattleCardId);
		}
		if (IsUnlock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsUnlock);
		}
		if (IsUnlockOutLook)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsUnlockOutLook);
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
		if (PhantomBattleCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomBattleCardId);
		}
		if (IsUnlock)
		{
			num += 2;
		}
		if (IsUnlockOutLook)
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
	public void MergeFrom(PhantomBattleCardInfo other)
	{
		if (other != null)
		{
			if (other.PhantomBattleCardId != 0)
			{
				PhantomBattleCardId = other.PhantomBattleCardId;
			}
			if (other.IsUnlock)
			{
				IsUnlock = other.IsUnlock;
			}
			if (other.IsUnlockOutLook)
			{
				IsUnlockOutLook = other.IsUnlockOutLook;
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
				PhantomBattleCardId = input.ReadInt32();
				break;
			case 16u:
				IsUnlock = input.ReadBool();
				break;
			case 24u:
				IsUnlockOutLook = input.ReadBool();
				break;
			}
		}
	}
}
