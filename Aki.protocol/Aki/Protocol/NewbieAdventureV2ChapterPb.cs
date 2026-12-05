using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewbieAdventureV2ChapterPb : IMessage<NewbieAdventureV2ChapterPb>, IMessage, IEquatable<NewbieAdventureV2ChapterPb>, IDeepCloneable<NewbieAdventureV2ChapterPb>, IBufferMessage
{
	private static readonly MessageParser<NewbieAdventureV2ChapterPb> _parser = new MessageParser<NewbieAdventureV2ChapterPb>((Func<NewbieAdventureV2ChapterPb>)(() => new NewbieAdventureV2ChapterPb()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int TaskFieldNumber = 2;

	private static readonly FieldCodec<ConditionTask> _repeated_task_codec = FieldCodec.ForMessage<ConditionTask>(18u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> task_ = new RepeatedField<ConditionTask>();

	public const int RewardRoleIdFieldNumber = 3;

	private bool rewardRoleId_;

	public const int RewardedRoleIdFieldNumber = 4;

	private int rewardedRoleId_;

	public const int RewardDropFieldNumber = 5;

	private bool rewardDrop_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NewbieAdventureV2ChapterPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> Task => task_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RewardRoleId
	{
		get
		{
			return rewardRoleId_;
		}
		set
		{
			rewardRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardedRoleId
	{
		get
		{
			return rewardedRoleId_;
		}
		set
		{
			rewardedRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RewardDrop
	{
		get
		{
			return rewardDrop_;
		}
		set
		{
			rewardDrop_ = value;
		}
	}

	public static NewbieAdventureV2ChapterPb Create()
	{
		return new NewbieAdventureV2ChapterPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieAdventureV2ChapterPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieAdventureV2ChapterPb(NewbieAdventureV2ChapterPb other)
		: this()
	{
		id_ = other.id_;
		task_ = other.task_.Clone();
		rewardRoleId_ = other.rewardRoleId_;
		rewardedRoleId_ = other.rewardedRoleId_;
		rewardDrop_ = other.rewardDrop_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieAdventureV2ChapterPb Clone()
	{
		return new NewbieAdventureV2ChapterPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewbieAdventureV2ChapterPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewbieAdventureV2ChapterPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (!task_.Equals(other.task_))
		{
			return false;
		}
		if (RewardRoleId != other.RewardRoleId)
		{
			return false;
		}
		if (RewardedRoleId != other.RewardedRoleId)
		{
			return false;
		}
		if (RewardDrop != other.RewardDrop)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= ((object)task_).GetHashCode();
		if (RewardRoleId)
		{
			num ^= RewardRoleId.GetHashCode();
		}
		if (RewardedRoleId != 0)
		{
			num ^= RewardedRoleId.GetHashCode();
		}
		if (RewardDrop)
		{
			num ^= RewardDrop.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		task_.WriteTo(ref output, _repeated_task_codec);
		if (RewardRoleId)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(RewardRoleId);
		}
		if (RewardedRoleId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RewardedRoleId);
		}
		if (RewardDrop)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(RewardDrop);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += task_.CalculateSize(_repeated_task_codec);
		if (RewardRoleId)
		{
			num += 2;
		}
		if (RewardedRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardedRoleId);
		}
		if (RewardDrop)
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
	public void MergeFrom(NewbieAdventureV2ChapterPb other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			task_.Add((IEnumerable<ConditionTask>)other.task_);
			if (other.RewardRoleId)
			{
				RewardRoleId = other.RewardRoleId;
			}
			if (other.RewardedRoleId != 0)
			{
				RewardedRoleId = other.RewardedRoleId;
			}
			if (other.RewardDrop)
			{
				RewardDrop = other.RewardDrop;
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
				Id = input.ReadInt32();
				break;
			case 18u:
				task_.AddEntriesFrom(ref input, _repeated_task_codec);
				break;
			case 24u:
				RewardRoleId = input.ReadBool();
				break;
			case 32u:
				RewardedRoleId = input.ReadInt32();
				break;
			case 40u:
				RewardDrop = input.ReadBool();
				break;
			}
		}
	}
}
