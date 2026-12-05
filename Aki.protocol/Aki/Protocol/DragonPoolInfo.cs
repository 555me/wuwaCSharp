using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DragonPoolInfo : IMessage<DragonPoolInfo>, IMessage, IEquatable<DragonPoolInfo>, IDeepCloneable<DragonPoolInfo>, IBufferMessage
{
	private static readonly MessageParser<DragonPoolInfo> _parser = new MessageParser<DragonPoolInfo>((Func<DragonPoolInfo>)(() => new DragonPoolInfo()));

	private UnknownFieldSet _unknownFields;

	public const int DragonPoolIdFieldNumber = 1;

	private int dragonPoolId_;

	public const int LevelFieldNumber = 3;

	private int level_;

	public const int InjectedCoreItemCountFieldNumber = 4;

	private int injectedCoreItemCount_;

	public const int LevelGainsFieldNumber = 5;

	private int levelGains_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DragonPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	public static DragonPoolInfo Create()
	{
		return new DragonPoolInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DragonPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DragonPoolInfo(DragonPoolInfo other)
		: this()
	{
		dragonPoolId_ = other.dragonPoolId_;
		level_ = other.level_;
		injectedCoreItemCount_ = other.injectedCoreItemCount_;
		levelGains_ = other.levelGains_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DragonPoolInfo Clone()
	{
		return new DragonPoolInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DragonPoolInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DragonPoolInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (DragonPoolId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(DragonPoolId);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Level);
		}
		if (InjectedCoreItemCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(InjectedCoreItemCount);
		}
		if (LevelGains != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(LevelGains);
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
	public void MergeFrom(DragonPoolInfo other)
	{
		if (other != null)
		{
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
			case 8u:
				DragonPoolId = input.ReadInt32();
				break;
			case 24u:
				Level = input.ReadInt32();
				break;
			case 32u:
				InjectedCoreItemCount = input.ReadInt32();
				break;
			case 40u:
				LevelGains = input.ReadInt32();
				break;
			}
		}
	}
}
