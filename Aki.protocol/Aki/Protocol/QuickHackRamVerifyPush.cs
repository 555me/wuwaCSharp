using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.QuickHackRamVerifyPush)]
public sealed class QuickHackRamVerifyPush : IMessage<QuickHackRamVerifyPush>, IMessage, IEquatable<QuickHackRamVerifyPush>, IDeepCloneable<QuickHackRamVerifyPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DeviceIDFieldNumber = 8;

	private int deviceID_;

	public const int QuickHackSkillIdListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_quickHackSkillIdList_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> quickHackSkillIdList_ = new RepeatedField<int>();

	public const int OpenQuickHackPreMessageIdFieldNumber = 15;

	private long openQuickHackPreMessageId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DeviceID
	{
		get
		{
			return deviceID_;
		}
		set
		{
			deviceID_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> QuickHackSkillIdList => quickHackSkillIdList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OpenQuickHackPreMessageId
	{
		get
		{
			return openQuickHackPreMessageId_;
		}
		set
		{
			openQuickHackPreMessageId_ = value;
		}
	}

	public static QuickHackRamVerifyPush Create()
	{
		return new QuickHackRamVerifyPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuickHackRamVerifyPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuickHackRamVerifyPush(QuickHackRamVerifyPush other)
		: this()
	{
		deviceID_ = other.deviceID_;
		quickHackSkillIdList_ = other.quickHackSkillIdList_.Clone();
		openQuickHackPreMessageId_ = other.openQuickHackPreMessageId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuickHackRamVerifyPush Clone()
	{
		return new QuickHackRamVerifyPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuickHackRamVerifyPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuickHackRamVerifyPush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DeviceID != other.DeviceID)
		{
			return false;
		}
		if (!quickHackSkillIdList_.Equals(other.quickHackSkillIdList_))
		{
			return false;
		}
		if (OpenQuickHackPreMessageId != other.OpenQuickHackPreMessageId)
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
		if (DeviceID != 0)
		{
			num ^= DeviceID.GetHashCode();
		}
		num ^= ((object)quickHackSkillIdList_).GetHashCode();
		if (OpenQuickHackPreMessageId != 0L)
		{
			num ^= OpenQuickHackPreMessageId.GetHashCode();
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
		quickHackSkillIdList_.WriteTo(ref output, _repeated_quickHackSkillIdList_codec);
		if (DeviceID != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(DeviceID);
		}
		if (OpenQuickHackPreMessageId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(OpenQuickHackPreMessageId);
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
		if (DeviceID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeviceID);
		}
		num += quickHackSkillIdList_.CalculateSize(_repeated_quickHackSkillIdList_codec);
		if (OpenQuickHackPreMessageId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OpenQuickHackPreMessageId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(QuickHackRamVerifyPush other)
	{
		if (other != null)
		{
			if (other.DeviceID != 0)
			{
				DeviceID = other.DeviceID;
			}
			quickHackSkillIdList_.Add((IEnumerable<int>)other.quickHackSkillIdList_);
			if (other.OpenQuickHackPreMessageId != 0L)
			{
				OpenQuickHackPreMessageId = other.OpenQuickHackPreMessageId;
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
			case 56u:
			case 58u:
				quickHackSkillIdList_.AddEntriesFrom(ref input, _repeated_quickHackSkillIdList_codec);
				break;
			case 64u:
				DeviceID = input.ReadInt32();
				break;
			case 120u:
				OpenQuickHackPreMessageId = input.ReadInt64();
				break;
			}
		}
	}
}
