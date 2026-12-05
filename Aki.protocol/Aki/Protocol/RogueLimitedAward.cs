using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueLimitedAward : IMessage<RogueLimitedAward>, IMessage, IEquatable<RogueLimitedAward>, IDeepCloneable<RogueLimitedAward>, IBufferMessage
{
	private static readonly MessageParser<RogueLimitedAward> _parser = new MessageParser<RogueLimitedAward>((Func<RogueLimitedAward>)(() => new RogueLimitedAward()));

	private UnknownFieldSet _unknownFields;

	public const int SignStateFieldNumber = 1;

	private SignState signState_;

	public const int CurProgressFieldNumber = 2;

	private int curProgress_;

	public const int MaxProgressFieldNumber = 3;

	private int maxProgress_;

	public const int ConfigIdFieldNumber = 4;

	private int configId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueLimitedAward> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SignState SignState
	{
		get
		{
			return signState_;
		}
		set
		{
			signState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurProgress
	{
		get
		{
			return curProgress_;
		}
		set
		{
			curProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxProgress
	{
		get
		{
			return maxProgress_;
		}
		set
		{
			maxProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	public static RogueLimitedAward Create()
	{
		return new RogueLimitedAward();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueLimitedAward()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueLimitedAward(RogueLimitedAward other)
		: this()
	{
		signState_ = other.signState_;
		curProgress_ = other.curProgress_;
		maxProgress_ = other.maxProgress_;
		configId_ = other.configId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueLimitedAward Clone()
	{
		return new RogueLimitedAward(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueLimitedAward);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueLimitedAward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SignState != other.SignState)
		{
			return false;
		}
		if (CurProgress != other.CurProgress)
		{
			return false;
		}
		if (MaxProgress != other.MaxProgress)
		{
			return false;
		}
		if (ConfigId != other.ConfigId)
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
		if (SignState != SignState.Lock)
		{
			num ^= SignState.GetHashCode();
		}
		if (CurProgress != 0)
		{
			num ^= CurProgress.GetHashCode();
		}
		if (MaxProgress != 0)
		{
			num ^= MaxProgress.GetHashCode();
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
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
		if (SignState != SignState.Lock)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)SignState);
		}
		if (CurProgress != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurProgress);
		}
		if (MaxProgress != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MaxProgress);
		}
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ConfigId);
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
		if (SignState != SignState.Lock)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SignState);
		}
		if (CurProgress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurProgress);
		}
		if (MaxProgress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxProgress);
		}
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueLimitedAward other)
	{
		if (other != null)
		{
			if (other.SignState != SignState.Lock)
			{
				SignState = other.SignState;
			}
			if (other.CurProgress != 0)
			{
				CurProgress = other.CurProgress;
			}
			if (other.MaxProgress != 0)
			{
				MaxProgress = other.MaxProgress;
			}
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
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
				SignState = (SignState)input.ReadEnum();
				break;
			case 16u:
				CurProgress = input.ReadInt32();
				break;
			case 24u:
				MaxProgress = input.ReadInt32();
				break;
			case 32u:
				ConfigId = input.ReadInt32();
				break;
			}
		}
	}
}
