using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HandInMingSuResponse)]
public sealed class HandInMingSuResponse : IMessage<HandInMingSuResponse>, IMessage, IEquatable<HandInMingSuResponse>, IDeepCloneable<HandInMingSuResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 14;

	private ErrorCode errorCode_;

	public const int DragonPoolIdFieldNumber = 10;

	private int dragonPoolId_;

	public const int LevelFieldNumber = 8;

	private int level_;

	public const int InjectedCoreItemCountFieldNumber = 6;

	private int injectedCoreItemCount_;

	public const int LevelGainsFieldNumber = 13;

	private int levelGains_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DragonPoolId
	{
		get
		{
			return dragonPoolId_;
		}
		set
		{
			dragonPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InjectedCoreItemCount
	{
		get
		{
			return injectedCoreItemCount_;
		}
		set
		{
			injectedCoreItemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelGains
	{
		get
		{
			return levelGains_;
		}
		set
		{
			levelGains_ = value;
		}
	}

	public static HandInMingSuResponse Create()
	{
		return new HandInMingSuResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HandInMingSuResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HandInMingSuResponse(HandInMingSuResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		dragonPoolId_ = other.dragonPoolId_;
		level_ = other.level_;
		injectedCoreItemCount_ = other.injectedCoreItemCount_;
		levelGains_ = other.levelGains_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HandInMingSuResponse Clone()
	{
		return new HandInMingSuResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HandInMingSuResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HandInMingSuResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (DragonPoolId != other.DragonPoolId)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (InjectedCoreItemCount != other.InjectedCoreItemCount)
		{
			return false;
		}
		if (LevelGains != other.LevelGains)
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (DragonPoolId != 0)
		{
			num ^= DragonPoolId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (InjectedCoreItemCount != 0)
		{
			num ^= InjectedCoreItemCount.GetHashCode();
		}
		if (LevelGains != 0)
		{
			num ^= LevelGains.GetHashCode();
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
		if (InjectedCoreItemCount != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(InjectedCoreItemCount);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(Level);
		}
		if (DragonPoolId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(DragonPoolId);
		}
		if (LevelGains != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(LevelGains);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)ErrorCode);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (DragonPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DragonPoolId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (InjectedCoreItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InjectedCoreItemCount);
		}
		if (LevelGains != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelGains);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HandInMingSuResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.DragonPoolId != 0)
			{
				DragonPoolId = other.DragonPoolId;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.InjectedCoreItemCount != 0)
			{
				InjectedCoreItemCount = other.InjectedCoreItemCount;
			}
			if (other.LevelGains != 0)
			{
				LevelGains = other.LevelGains;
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
			case 48u:
				InjectedCoreItemCount = input.ReadInt32();
				break;
			case 64u:
				Level = input.ReadInt32();
				break;
			case 80u:
				DragonPoolId = input.ReadInt32();
				break;
			case 104u:
				LevelGains = input.ReadInt32();
				break;
			case 112u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
