using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FlagChallengeRoleLevelInfo : IMessage<FlagChallengeRoleLevelInfo>, IMessage, IEquatable<FlagChallengeRoleLevelInfo>, IDeepCloneable<FlagChallengeRoleLevelInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PerLevelFieldNumber = 1;

	private int perLevel_;

	public const int PerExpFieldNumber = 2;

	private int perExp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PerLevel
	{
		get
		{
			return perLevel_;
		}
		set
		{
			perLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PerExp
	{
		get
		{
			return perExp_;
		}
		set
		{
			perExp_ = value;
		}
	}

	public static FlagChallengeRoleLevelInfo Create()
	{
		return new FlagChallengeRoleLevelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeRoleLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeRoleLevelInfo(FlagChallengeRoleLevelInfo other)
		: this()
	{
		perLevel_ = other.perLevel_;
		perExp_ = other.perExp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeRoleLevelInfo Clone()
	{
		return new FlagChallengeRoleLevelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlagChallengeRoleLevelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlagChallengeRoleLevelInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PerLevel != other.PerLevel)
		{
			return false;
		}
		if (PerExp != other.PerExp)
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
		if (PerLevel != 0)
		{
			num ^= PerLevel.GetHashCode();
		}
		if (PerExp != 0)
		{
			num ^= PerExp.GetHashCode();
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
		if (PerLevel != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PerLevel);
		}
		if (PerExp != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PerExp);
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
		if (PerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PerLevel);
		}
		if (PerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PerExp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlagChallengeRoleLevelInfo other)
	{
		if (other != null)
		{
			if (other.PerLevel != 0)
			{
				PerLevel = other.PerLevel;
			}
			if (other.PerExp != 0)
			{
				PerExp = other.PerExp;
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
				PerLevel = input.ReadInt32();
				break;
			case 16u:
				PerExp = input.ReadInt32();
				break;
			}
		}
	}
}
