using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorFightActivityPb : IMessage<MotorFightActivityPb>, IMessage, IEquatable<MotorFightActivityPb>, IDeepCloneable<MotorFightActivityPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MotorFightLevelPbFieldNumber = 2;

	private static readonly FieldCodec<MotorFightLevelPb> _repeated_motorFightLevelPb_codec = FieldCodec.ForMessage<MotorFightLevelPb>(18u, Aki.Protocol.MotorFightLevelPb.Parser);

	private readonly RepeatedField<MotorFightLevelPb> motorFightLevelPb_ = new RepeatedField<MotorFightLevelPb>();

	public const int TaskFieldNumber = 3;

	private static readonly FieldCodec<ConditionTask> _repeated_task_codec = FieldCodec.ForMessage<ConditionTask>(26u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> task_ = new RepeatedField<ConditionTask>();

	public const int TalentTreeFieldNumber = 4;

	private MotorFightTalentTreePb talentTree_;

	public const int UnlockedItemFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_unlockedItem_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> unlockedItem_ = new RepeatedField<int>();

	public const int UnlockedRoleFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_unlockedRole_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> unlockedRole_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorFightLevelPb> MotorFightLevelPb => motorFightLevelPb_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> Task => task_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightTalentTreePb TalentTree
	{
		get
		{
			return talentTree_;
		}
		set
		{
			talentTree_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockedItem => unlockedItem_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockedRole => unlockedRole_;

	public static MotorFightActivityPb Create()
	{
		return new MotorFightActivityPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightActivityPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightActivityPb(MotorFightActivityPb other)
		: this()
	{
		motorFightLevelPb_ = other.motorFightLevelPb_.Clone();
		task_ = other.task_.Clone();
		talentTree_ = ((other.talentTree_ != null) ? other.talentTree_.Clone() : null);
		unlockedItem_ = other.unlockedItem_.Clone();
		unlockedRole_ = other.unlockedRole_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightActivityPb Clone()
	{
		return new MotorFightActivityPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightActivityPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightActivityPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!motorFightLevelPb_.Equals(other.motorFightLevelPb_))
		{
			return false;
		}
		if (!task_.Equals(other.task_))
		{
			return false;
		}
		if (!object.Equals(TalentTree, other.TalentTree))
		{
			return false;
		}
		if (!unlockedItem_.Equals(other.unlockedItem_))
		{
			return false;
		}
		if (!unlockedRole_.Equals(other.unlockedRole_))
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
		num ^= ((object)motorFightLevelPb_).GetHashCode();
		num ^= ((object)task_).GetHashCode();
		if (talentTree_ != null)
		{
			num ^= TalentTree.GetHashCode();
		}
		num ^= ((object)unlockedItem_).GetHashCode();
		num ^= ((object)unlockedRole_).GetHashCode();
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
		motorFightLevelPb_.WriteTo(ref output, _repeated_motorFightLevelPb_codec);
		task_.WriteTo(ref output, _repeated_task_codec);
		if (talentTree_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)TalentTree);
		}
		unlockedItem_.WriteTo(ref output, _repeated_unlockedItem_codec);
		unlockedRole_.WriteTo(ref output, _repeated_unlockedRole_codec);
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
		num += motorFightLevelPb_.CalculateSize(_repeated_motorFightLevelPb_codec);
		num += task_.CalculateSize(_repeated_task_codec);
		if (talentTree_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TalentTree);
		}
		num += unlockedItem_.CalculateSize(_repeated_unlockedItem_codec);
		num += unlockedRole_.CalculateSize(_repeated_unlockedRole_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightActivityPb other)
	{
		if (other == null)
		{
			return;
		}
		motorFightLevelPb_.Add((IEnumerable<MotorFightLevelPb>)other.motorFightLevelPb_);
		task_.Add((IEnumerable<ConditionTask>)other.task_);
		if (other.talentTree_ != null)
		{
			if (talentTree_ == null)
			{
				TalentTree = new MotorFightTalentTreePb();
			}
			TalentTree.MergeFrom(other.TalentTree);
		}
		unlockedItem_.Add((IEnumerable<int>)other.unlockedItem_);
		unlockedRole_.Add((IEnumerable<int>)other.unlockedRole_);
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
			case 18u:
				motorFightLevelPb_.AddEntriesFrom(ref input, _repeated_motorFightLevelPb_codec);
				break;
			case 26u:
				task_.AddEntriesFrom(ref input, _repeated_task_codec);
				break;
			case 34u:
				if (talentTree_ == null)
				{
					TalentTree = new MotorFightTalentTreePb();
				}
				input.ReadMessage((IMessage)(object)TalentTree);
				break;
			case 40u:
			case 42u:
				unlockedItem_.AddEntriesFrom(ref input, _repeated_unlockedItem_codec);
				break;
			case 48u:
			case 50u:
				unlockedRole_.AddEntriesFrom(ref input, _repeated_unlockedRole_codec);
				break;
			}
		}
	}
}
