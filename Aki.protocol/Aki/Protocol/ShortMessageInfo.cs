using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ShortMessageInfo : IMessage<ShortMessageInfo>, IMessage, IEquatable<ShortMessageInfo>, IDeepCloneable<ShortMessageInfo>, IBufferMessage
{
	private static readonly MessageParser<ShortMessageInfo> _parser = new MessageParser<ShortMessageInfo>((Func<ShortMessageInfo>)(() => new ShortMessageInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int configId_;

	public const int LastConfigIdFieldNumber = 2;

	private int lastConfigId_;

	public const int IsReadFieldNumber = 3;

	private bool isRead_;

	public const int IsReceivedFieldNumber = 4;

	private bool isReceived_;

	public const int OptionsFieldNumber = 5;

	private static readonly Codec<int, int> _map_options_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 42u);

	private readonly MapField<int, int> options_ = new MapField<int, int>();

	public const int UnlockTimeFieldNumber = 6;

	private long unlockTime_;

	public const int IsFinishFieldNumber = 7;

	private bool isFinish_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ShortMessageInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastConfigId
	{
		get
		{
			return lastConfigId_;
		}
		set
		{
			lastConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsRead
	{
		get
		{
			return isRead_;
		}
		set
		{
			isRead_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsReceived
	{
		get
		{
			return isReceived_;
		}
		set
		{
			isReceived_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> Options => options_;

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
	public bool IsFinish
	{
		get
		{
			return isFinish_;
		}
		set
		{
			isFinish_ = value;
		}
	}

	public static ShortMessageInfo Create()
	{
		return new ShortMessageInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageInfo(ShortMessageInfo other)
		: this()
	{
		configId_ = other.configId_;
		lastConfigId_ = other.lastConfigId_;
		isRead_ = other.isRead_;
		isReceived_ = other.isReceived_;
		options_ = other.options_.Clone();
		unlockTime_ = other.unlockTime_;
		isFinish_ = other.isFinish_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageInfo Clone()
	{
		return new ShortMessageInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShortMessageInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShortMessageInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (LastConfigId != other.LastConfigId)
		{
			return false;
		}
		if (IsRead != other.IsRead)
		{
			return false;
		}
		if (IsReceived != other.IsReceived)
		{
			return false;
		}
		if (!Options.Equals(other.Options))
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (IsFinish != other.IsFinish)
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
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (LastConfigId != 0)
		{
			num ^= LastConfigId.GetHashCode();
		}
		if (IsRead)
		{
			num ^= IsRead.GetHashCode();
		}
		if (IsReceived)
		{
			num ^= IsReceived.GetHashCode();
		}
		num ^= ((object)Options).GetHashCode();
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (IsFinish)
		{
			num ^= IsFinish.GetHashCode();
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
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConfigId);
		}
		if (LastConfigId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LastConfigId);
		}
		if (IsRead)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsRead);
		}
		if (IsReceived)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsReceived);
		}
		options_.WriteTo(ref output, _map_options_codec);
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(UnlockTime);
		}
		if (IsFinish)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsFinish);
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
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (LastConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastConfigId);
		}
		if (IsRead)
		{
			num += 2;
		}
		if (IsReceived)
		{
			num += 2;
		}
		num += options_.CalculateSize(_map_options_codec);
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (IsFinish)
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
	public void MergeFrom(ShortMessageInfo other)
	{
		if (other != null)
		{
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
			}
			if (other.LastConfigId != 0)
			{
				LastConfigId = other.LastConfigId;
			}
			if (other.IsRead)
			{
				IsRead = other.IsRead;
			}
			if (other.IsReceived)
			{
				IsReceived = other.IsReceived;
			}
			options_.MergeFrom((IDictionary<int, int>)other.options_);
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			if (other.IsFinish)
			{
				IsFinish = other.IsFinish;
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
				ConfigId = input.ReadInt32();
				break;
			case 16u:
				LastConfigId = input.ReadInt32();
				break;
			case 24u:
				IsRead = input.ReadBool();
				break;
			case 32u:
				IsReceived = input.ReadBool();
				break;
			case 42u:
				options_.AddEntriesFrom(ref input, _map_options_codec);
				break;
			case 48u:
				UnlockTime = input.ReadInt64();
				break;
			case 56u:
				IsFinish = input.ReadBool();
				break;
			}
		}
	}
}
