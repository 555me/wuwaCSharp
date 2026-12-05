using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SkillNodeInfo : IMessage<SkillNodeInfo>, IMessage, IEquatable<SkillNodeInfo>, IDeepCloneable<SkillNodeInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SubProtocolFieldNumber = 1;

	private int subProtocol_;

	public const int MontageIndexFieldNumber = 2;

	private int montageIndex_;

	public const int SpeedRatioFieldNumber = 3;

	private float speedRatio_;

	public const int SkillSingleIdFieldNumber = 4;

	private int skillSingleId_;

	public const int SkillIndexFieldNumber = 5;

	private int skillIndex_;

	public const int StartSectionFieldNumber = 6;

	private string startSection_ = "";

	public const int StartTimeSecondsFieldNumber = 7;

	private float startTimeSeconds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SubProtocol
	{
		get
		{
			return subProtocol_;
		}
		set
		{
			subProtocol_ = value;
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
	public int SkillSingleId
	{
		get
		{
			return skillSingleId_;
		}
		set
		{
			skillSingleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillIndex
	{
		get
		{
			return skillIndex_;
		}
		set
		{
			skillIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string StartSection
	{
		get
		{
			return startSection_;
		}
		set
		{
			startSection_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float StartTimeSeconds
	{
		get
		{
			return startTimeSeconds_;
		}
		set
		{
			startTimeSeconds_ = value;
		}
	}

	public static SkillNodeInfo Create()
	{
		return new SkillNodeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillNodeInfo(SkillNodeInfo other)
		: this()
	{
		subProtocol_ = other.subProtocol_;
		montageIndex_ = other.montageIndex_;
		speedRatio_ = other.speedRatio_;
		skillSingleId_ = other.skillSingleId_;
		skillIndex_ = other.skillIndex_;
		startSection_ = other.startSection_;
		startTimeSeconds_ = other.startTimeSeconds_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillNodeInfo Clone()
	{
		return new SkillNodeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SkillNodeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SkillNodeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SubProtocol != other.SubProtocol)
		{
			return false;
		}
		if (MontageIndex != other.MontageIndex)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(SpeedRatio, other.SpeedRatio))
		{
			return false;
		}
		if (SkillSingleId != other.SkillSingleId)
		{
			return false;
		}
		if (SkillIndex != other.SkillIndex)
		{
			return false;
		}
		if (StartSection != other.StartSection)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(StartTimeSeconds, other.StartTimeSeconds))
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
		if (SubProtocol != 0)
		{
			num ^= SubProtocol.GetHashCode();
		}
		if (MontageIndex != 0)
		{
			num ^= MontageIndex.GetHashCode();
		}
		if (SpeedRatio != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(SpeedRatio);
		}
		if (SkillSingleId != 0)
		{
			num ^= SkillSingleId.GetHashCode();
		}
		if (SkillIndex != 0)
		{
			num ^= SkillIndex.GetHashCode();
		}
		if (StartSection.Length != 0)
		{
			num ^= StartSection.GetHashCode();
		}
		if (StartTimeSeconds != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(StartTimeSeconds);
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
		if (SubProtocol != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SubProtocol);
		}
		if (MontageIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MontageIndex);
		}
		if (SpeedRatio != 0f)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(SpeedRatio);
		}
		if (SkillSingleId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(SkillSingleId);
		}
		if (SkillIndex != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(SkillIndex);
		}
		if (StartSection.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(StartSection);
		}
		if (StartTimeSeconds != 0f)
		{
			output.WriteRawTag((byte)61);
			output.WriteFloat(StartTimeSeconds);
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
		if (SubProtocol != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubProtocol);
		}
		if (MontageIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MontageIndex);
		}
		if (SpeedRatio != 0f)
		{
			num += 5;
		}
		if (SkillSingleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillSingleId);
		}
		if (SkillIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillIndex);
		}
		if (StartSection.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartSection);
		}
		if (StartTimeSeconds != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SkillNodeInfo other)
	{
		if (other != null)
		{
			if (other.SubProtocol != 0)
			{
				SubProtocol = other.SubProtocol;
			}
			if (other.MontageIndex != 0)
			{
				MontageIndex = other.MontageIndex;
			}
			if (other.SpeedRatio != 0f)
			{
				SpeedRatio = other.SpeedRatio;
			}
			if (other.SkillSingleId != 0)
			{
				SkillSingleId = other.SkillSingleId;
			}
			if (other.SkillIndex != 0)
			{
				SkillIndex = other.SkillIndex;
			}
			if (other.StartSection.Length != 0)
			{
				StartSection = other.StartSection;
			}
			if (other.StartTimeSeconds != 0f)
			{
				StartTimeSeconds = other.StartTimeSeconds;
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
				SubProtocol = input.ReadInt32();
				break;
			case 16u:
				MontageIndex = input.ReadInt32();
				break;
			case 29u:
				SpeedRatio = input.ReadFloat();
				break;
			case 32u:
				SkillSingleId = input.ReadInt32();
				break;
			case 40u:
				SkillIndex = input.ReadInt32();
				break;
			case 50u:
				StartSection = input.ReadString();
				break;
			case 61u:
				StartTimeSeconds = input.ReadFloat();
				break;
			}
		}
	}
}
