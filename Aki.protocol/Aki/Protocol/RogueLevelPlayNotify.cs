using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueLevelPlayNotify)]
public sealed class RogueLevelPlayNotify : IMessage<RogueLevelPlayNotify>, IMessage, IEquatable<RogueLevelPlayNotify>, IDeepCloneable<RogueLevelPlayNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 12;

	private int configId_;

	public const int IsSuccessFieldNumber = 6;

	private bool isSuccess_;

	public const int IsNewRecordFieldNumber = 13;

	private bool isNewRecord_;

	public const int UseTimeFieldNumber = 11;

	private int useTime_;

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
	public bool IsSuccess
	{
		get
		{
			return isSuccess_;
		}
		set
		{
			isSuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNewRecord
	{
		get
		{
			return isNewRecord_;
		}
		set
		{
			isNewRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UseTime
	{
		get
		{
			return useTime_;
		}
		set
		{
			useTime_ = value;
		}
	}

	public static RogueLevelPlayNotify Create()
	{
		return new RogueLevelPlayNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueLevelPlayNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueLevelPlayNotify(RogueLevelPlayNotify other)
		: this()
	{
		configId_ = other.configId_;
		isSuccess_ = other.isSuccess_;
		isNewRecord_ = other.isNewRecord_;
		useTime_ = other.useTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueLevelPlayNotify Clone()
	{
		return new RogueLevelPlayNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueLevelPlayNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueLevelPlayNotify other)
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
		if (IsSuccess != other.IsSuccess)
		{
			return false;
		}
		if (IsNewRecord != other.IsNewRecord)
		{
			return false;
		}
		if (UseTime != other.UseTime)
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
		if (IsSuccess)
		{
			num ^= IsSuccess.GetHashCode();
		}
		if (IsNewRecord)
		{
			num ^= IsNewRecord.GetHashCode();
		}
		if (UseTime != 0)
		{
			num ^= UseTime.GetHashCode();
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
		if (IsSuccess)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsSuccess);
		}
		if (UseTime != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(UseTime);
		}
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ConfigId);
		}
		if (IsNewRecord)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(IsNewRecord);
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
		if (IsSuccess)
		{
			num += 2;
		}
		if (IsNewRecord)
		{
			num += 2;
		}
		if (UseTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueLevelPlayNotify other)
	{
		if (other != null)
		{
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
			}
			if (other.IsSuccess)
			{
				IsSuccess = other.IsSuccess;
			}
			if (other.IsNewRecord)
			{
				IsNewRecord = other.IsNewRecord;
			}
			if (other.UseTime != 0)
			{
				UseTime = other.UseTime;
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
				IsSuccess = input.ReadBool();
				break;
			case 88u:
				UseTime = input.ReadInt32();
				break;
			case 96u:
				ConfigId = input.ReadInt32();
				break;
			case 104u:
				IsNewRecord = input.ReadBool();
				break;
			}
		}
	}
}
