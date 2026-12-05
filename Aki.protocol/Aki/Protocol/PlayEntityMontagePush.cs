using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayEntityMontagePush)]
public sealed class PlayEntityMontagePush : IMessage<PlayEntityMontagePush>, IMessage, IEquatable<PlayEntityMontagePush>, IDeepCloneable<PlayEntityMontagePush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MontageNameFieldNumber = 4;

	private string montageName_ = "";

	public const int MontageHashCodeFieldNumber = 10;

	private int montageHashCode_;

	public const int SpeedRatioFieldNumber = 13;

	private float speedRatio_;

	public const int StartSectionFieldNumber = 5;

	private string startSection_ = "";

	public const int StartTimeSecondsFieldNumber = 2;

	private float startTimeSeconds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MontageName
	{
		get
		{
			return montageName_;
		}
		set
		{
			montageName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MontageHashCode
	{
		get
		{
			return montageHashCode_;
		}
		set
		{
			montageHashCode_ = value;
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

	public static PlayEntityMontagePush Create()
	{
		return new PlayEntityMontagePush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayEntityMontagePush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayEntityMontagePush(PlayEntityMontagePush other)
		: this()
	{
		montageName_ = other.montageName_;
		montageHashCode_ = other.montageHashCode_;
		speedRatio_ = other.speedRatio_;
		startSection_ = other.startSection_;
		startTimeSeconds_ = other.startTimeSeconds_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayEntityMontagePush Clone()
	{
		return new PlayEntityMontagePush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayEntityMontagePush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayEntityMontagePush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MontageName != other.MontageName)
		{
			return false;
		}
		if (MontageHashCode != other.MontageHashCode)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(SpeedRatio, other.SpeedRatio))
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
		if (MontageName.Length != 0)
		{
			num ^= MontageName.GetHashCode();
		}
		if (MontageHashCode != 0)
		{
			num ^= MontageHashCode.GetHashCode();
		}
		if (SpeedRatio != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(SpeedRatio);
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
		if (StartTimeSeconds != 0f)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(StartTimeSeconds);
		}
		if (MontageName.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(MontageName);
		}
		if (StartSection.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(StartSection);
		}
		if (MontageHashCode != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(MontageHashCode);
		}
		if (SpeedRatio != 0f)
		{
			output.WriteRawTag((byte)109);
			output.WriteFloat(SpeedRatio);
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
		if (MontageName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MontageName);
		}
		if (MontageHashCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MontageHashCode);
		}
		if (SpeedRatio != 0f)
		{
			num += 5;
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
	public void MergeFrom(PlayEntityMontagePush other)
	{
		if (other != null)
		{
			if (other.MontageName.Length != 0)
			{
				MontageName = other.MontageName;
			}
			if (other.MontageHashCode != 0)
			{
				MontageHashCode = other.MontageHashCode;
			}
			if (other.SpeedRatio != 0f)
			{
				SpeedRatio = other.SpeedRatio;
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
			case 21u:
				StartTimeSeconds = input.ReadFloat();
				break;
			case 34u:
				MontageName = input.ReadString();
				break;
			case 42u:
				StartSection = input.ReadString();
				break;
			case 80u:
				MontageHashCode = input.ReadInt32();
				break;
			case 109u:
				SpeedRatio = input.ReadFloat();
				break;
			}
		}
	}
}
