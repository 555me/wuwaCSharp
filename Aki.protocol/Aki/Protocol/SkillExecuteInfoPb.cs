using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SkillExecuteInfoPb : IMessage<SkillExecuteInfoPb>, IMessage, IEquatable<SkillExecuteInfoPb>, IDeepCloneable<SkillExecuteInfoPb>, IBufferMessage
{
	private static readonly MessageParser<SkillExecuteInfoPb> _parser = new MessageParser<SkillExecuteInfoPb>((Func<SkillExecuteInfoPb>)(() => new SkillExecuteInfoPb()));

	private UnknownFieldSet _unknownFields;

	public const int UseSkillInfoFieldNumber = 1;

	private UseSkillInformation useSkillInfo_;

	public const int MontageIndexFieldNumber = 2;

	private int montageIndex_;

	public const int MontagePlayTimeFieldNumber = 3;

	private int montagePlayTime_;

	public const int SectionFieldNumber = 4;

	private string section_ = "";

	public const int SpeedRatioFieldNumber = 5;

	private float speedRatio_;

	public const int MessageIdFieldNumber = 6;

	private long messageId_;

	public const int MontageContextFieldNumber = 7;

	private long montageContext_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SkillExecuteInfoPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillInformation UseSkillInfo
	{
		get
		{
			return useSkillInfo_;
		}
		set
		{
			useSkillInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MontageIndex
	{
		get
		{
			return montageIndex_;
		}
		set
		{
			montageIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MontagePlayTime
	{
		get
		{
			return montagePlayTime_;
		}
		set
		{
			montagePlayTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Section
	{
		get
		{
			return section_;
		}
		set
		{
			section_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float SpeedRatio
	{
		get
		{
			return speedRatio_;
		}
		set
		{
			speedRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MessageId
	{
		get
		{
			return messageId_;
		}
		set
		{
			messageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MontageContext
	{
		get
		{
			return montageContext_;
		}
		set
		{
			montageContext_ = value;
		}
	}

	public static SkillExecuteInfoPb Create()
	{
		return new SkillExecuteInfoPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillExecuteInfoPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillExecuteInfoPb(SkillExecuteInfoPb other)
		: this()
	{
		useSkillInfo_ = ((other.useSkillInfo_ != null) ? other.useSkillInfo_.Clone() : null);
		montageIndex_ = other.montageIndex_;
		montagePlayTime_ = other.montagePlayTime_;
		section_ = other.section_;
		speedRatio_ = other.speedRatio_;
		messageId_ = other.messageId_;
		montageContext_ = other.montageContext_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillExecuteInfoPb Clone()
	{
		return new SkillExecuteInfoPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SkillExecuteInfoPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SkillExecuteInfoPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(UseSkillInfo, other.UseSkillInfo))
		{
			return false;
		}
		if (MontageIndex != other.MontageIndex)
		{
			return false;
		}
		if (MontagePlayTime != other.MontagePlayTime)
		{
			return false;
		}
		if (Section != other.Section)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(SpeedRatio, other.SpeedRatio))
		{
			return false;
		}
		if (MessageId != other.MessageId)
		{
			return false;
		}
		if (MontageContext != other.MontageContext)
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
		if (useSkillInfo_ != null)
		{
			num ^= UseSkillInfo.GetHashCode();
		}
		if (MontageIndex != 0)
		{
			num ^= MontageIndex.GetHashCode();
		}
		if (MontagePlayTime != 0)
		{
			num ^= MontagePlayTime.GetHashCode();
		}
		if (Section.Length != 0)
		{
			num ^= Section.GetHashCode();
		}
		if (SpeedRatio != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(SpeedRatio);
		}
		if (MessageId != 0L)
		{
			num ^= MessageId.GetHashCode();
		}
		if (MontageContext != 0L)
		{
			num ^= MontageContext.GetHashCode();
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
		if (useSkillInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)UseSkillInfo);
		}
		if (MontageIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MontageIndex);
		}
		if (MontagePlayTime != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MontagePlayTime);
		}
		if (Section.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(Section);
		}
		if (SpeedRatio != 0f)
		{
			output.WriteRawTag((byte)45);
			output.WriteFloat(SpeedRatio);
		}
		if (MessageId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(MessageId);
		}
		if (MontageContext != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(MontageContext);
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
		if (useSkillInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UseSkillInfo);
		}
		if (MontageIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MontageIndex);
		}
		if (MontagePlayTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MontagePlayTime);
		}
		if (Section.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Section);
		}
		if (SpeedRatio != 0f)
		{
			num += 5;
		}
		if (MessageId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MessageId);
		}
		if (MontageContext != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MontageContext);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SkillExecuteInfoPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.useSkillInfo_ != null)
		{
			if (useSkillInfo_ == null)
			{
				UseSkillInfo = new UseSkillInformation();
			}
			UseSkillInfo.MergeFrom(other.UseSkillInfo);
		}
		if (other.MontageIndex != 0)
		{
			MontageIndex = other.MontageIndex;
		}
		if (other.MontagePlayTime != 0)
		{
			MontagePlayTime = other.MontagePlayTime;
		}
		if (other.Section.Length != 0)
		{
			Section = other.Section;
		}
		if (other.SpeedRatio != 0f)
		{
			SpeedRatio = other.SpeedRatio;
		}
		if (other.MessageId != 0L)
		{
			MessageId = other.MessageId;
		}
		if (other.MontageContext != 0L)
		{
			MontageContext = other.MontageContext;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 10u:
				if (useSkillInfo_ == null)
				{
					UseSkillInfo = new UseSkillInformation();
				}
				input.ReadMessage((IMessage)(object)UseSkillInfo);
				break;
			case 16u:
				MontageIndex = input.ReadInt32();
				break;
			case 24u:
				MontagePlayTime = input.ReadInt32();
				break;
			case 34u:
				Section = input.ReadString();
				break;
			case 45u:
				SpeedRatio = input.ReadFloat();
				break;
			case 48u:
				MessageId = input.ReadInt64();
				break;
			case 56u:
				MontageContext = input.ReadInt64();
				break;
			}
		}
	}
}
