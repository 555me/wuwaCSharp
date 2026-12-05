using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FloroRanchStartPlayRequest)]
public sealed class FloroRanchStartPlayRequest : IMessage<FloroRanchStartPlayRequest>, IMessage, IEquatable<FloroRanchStartPlayRequest>, IDeepCloneable<FloroRanchStartPlayRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 7;

	private int activityId_;

	public const int SubInsIdFieldNumber = 5;

	private int subInsId_;

	public const int RacesFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_races_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> races_ = new RepeatedField<int>();

	public const int SkillIdFieldNumber = 11;

	private int skillId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SubInsId
	{
		get
		{
			return subInsId_;
		}
		set
		{
			subInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Races => races_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillId
	{
		get
		{
			return skillId_;
		}
		set
		{
			skillId_ = value;
		}
	}

	public static FloroRanchStartPlayRequest Create()
	{
		return new FloroRanchStartPlayRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchStartPlayRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchStartPlayRequest(FloroRanchStartPlayRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		subInsId_ = other.subInsId_;
		races_ = other.races_.Clone();
		skillId_ = other.skillId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchStartPlayRequest Clone()
	{
		return new FloroRanchStartPlayRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchStartPlayRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchStartPlayRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (SubInsId != other.SubInsId)
		{
			return false;
		}
		if (!races_.Equals(other.races_))
		{
			return false;
		}
		if (SkillId != other.SkillId)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (SubInsId != 0)
		{
			num ^= SubInsId.GetHashCode();
		}
		num ^= ((object)races_).GetHashCode();
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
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
		if (SubInsId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(SubInsId);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ActivityId);
		}
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(SkillId);
		}
		races_.WriteTo(ref output, _repeated_races_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (SubInsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubInsId);
		}
		num += races_.CalculateSize(_repeated_races_codec);
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchStartPlayRequest other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.SubInsId != 0)
			{
				SubInsId = other.SubInsId;
			}
			races_.Add((IEnumerable<int>)other.races_);
			if (other.SkillId != 0)
			{
				SkillId = other.SkillId;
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
			case 40u:
				SubInsId = input.ReadInt32();
				break;
			case 56u:
				ActivityId = input.ReadInt32();
				break;
			case 88u:
				SkillId = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				races_.AddEntriesFrom(ref input, _repeated_races_codec);
				break;
			}
		}
	}
}
