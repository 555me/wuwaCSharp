using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DailyQuestChangePreferRequest)]
public sealed class DailyQuestChangePreferRequest : IMessage<DailyQuestChangePreferRequest>, IMessage, IEquatable<DailyQuestChangePreferRequest>, IDeepCloneable<DailyQuestChangePreferRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetAreaFieldNumber = 15;

	private int targetArea_;

	public const int TargetInfluenceFieldNumber = 2;

	private int targetInfluence_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetArea
	{
		get
		{
			return targetArea_;
		}
		set
		{
			targetArea_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetInfluence
	{
		get
		{
			return targetInfluence_;
		}
		set
		{
			targetInfluence_ = value;
		}
	}

	public static DailyQuestChangePreferRequest Create()
	{
		return new DailyQuestChangePreferRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyQuestChangePreferRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyQuestChangePreferRequest(DailyQuestChangePreferRequest other)
		: this()
	{
		targetArea_ = other.targetArea_;
		targetInfluence_ = other.targetInfluence_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyQuestChangePreferRequest Clone()
	{
		return new DailyQuestChangePreferRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DailyQuestChangePreferRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DailyQuestChangePreferRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetArea != other.TargetArea)
		{
			return false;
		}
		if (TargetInfluence != other.TargetInfluence)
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
		if (TargetArea != 0)
		{
			num ^= TargetArea.GetHashCode();
		}
		if (TargetInfluence != 0)
		{
			num ^= TargetInfluence.GetHashCode();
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
		if (TargetInfluence != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TargetInfluence);
		}
		if (TargetArea != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(TargetArea);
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
		if (TargetArea != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetArea);
		}
		if (TargetInfluence != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetInfluence);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DailyQuestChangePreferRequest other)
	{
		if (other != null)
		{
			if (other.TargetArea != 0)
			{
				TargetArea = other.TargetArea;
			}
			if (other.TargetInfluence != 0)
			{
				TargetInfluence = other.TargetInfluence;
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
			case 16u:
				TargetInfluence = input.ReadInt32();
				break;
			case 120u:
				TargetArea = input.ReadInt32();
				break;
			}
		}
	}
}
