using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PinballActivityData : IMessage<PinballActivityData>, IMessage, IEquatable<PinballActivityData>, IDeepCloneable<PinballActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChaptersFieldNumber = 1;

	private static readonly FieldCodec<PinballChapterData> _repeated_chapters_codec = FieldCodec.ForMessage<PinballChapterData>(10u, PinballChapterData.Parser);

	private readonly RepeatedField<PinballChapterData> chapters_ = new RepeatedField<PinballChapterData>();

	public const int LevelsFieldNumber = 2;

	private static readonly FieldCodec<PinballLevelData> _repeated_levels_codec = FieldCodec.ForMessage<PinballLevelData>(18u, PinballLevelData.Parser);

	private readonly RepeatedField<PinballLevelData> levels_ = new RepeatedField<PinballLevelData>();

	public const int WeaponsFieldNumber = 3;

	private PinballWeapons weapons_;

	public const int RolesFieldNumber = 4;

	private PinballRoles roles_;

	public const int ConditionTasksFieldNumber = 5;

	private static readonly FieldCodec<ConditionTask> _repeated_conditionTasks_codec = FieldCodec.ForMessage<ConditionTask>(42u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> conditionTasks_ = new RepeatedField<ConditionTask>();

	public const int GroupFormationsFieldNumber = 6;

	private static readonly FieldCodec<GroupFormation> _repeated_groupFormations_codec = FieldCodec.ForMessage<GroupFormation>(50u, GroupFormation.Parser);

	private readonly RepeatedField<GroupFormation> groupFormations_ = new RepeatedField<GroupFormation>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PinballChapterData> Chapters => chapters_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PinballLevelData> Levels => levels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballWeapons Weapons
	{
		get
		{
			return weapons_;
		}
		set
		{
			weapons_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballRoles Roles
	{
		get
		{
			return roles_;
		}
		set
		{
			roles_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> ConditionTasks => conditionTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GroupFormation> GroupFormations => groupFormations_;

	public static PinballActivityData Create()
	{
		return new PinballActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballActivityData(PinballActivityData other)
		: this()
	{
		chapters_ = other.chapters_.Clone();
		levels_ = other.levels_.Clone();
		weapons_ = ((other.weapons_ != null) ? other.weapons_.Clone() : null);
		roles_ = ((other.roles_ != null) ? other.roles_.Clone() : null);
		conditionTasks_ = other.conditionTasks_.Clone();
		groupFormations_ = other.groupFormations_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballActivityData Clone()
	{
		return new PinballActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!chapters_.Equals(other.chapters_))
		{
			return false;
		}
		if (!levels_.Equals(other.levels_))
		{
			return false;
		}
		if (!object.Equals(Weapons, other.Weapons))
		{
			return false;
		}
		if (!object.Equals(Roles, other.Roles))
		{
			return false;
		}
		if (!conditionTasks_.Equals(other.conditionTasks_))
		{
			return false;
		}
		if (!groupFormations_.Equals(other.groupFormations_))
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
		num ^= ((object)chapters_).GetHashCode();
		num ^= ((object)levels_).GetHashCode();
		if (weapons_ != null)
		{
			num ^= Weapons.GetHashCode();
		}
		if (roles_ != null)
		{
			num ^= Roles.GetHashCode();
		}
		num ^= ((object)conditionTasks_).GetHashCode();
		num ^= ((object)groupFormations_).GetHashCode();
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
		chapters_.WriteTo(ref output, _repeated_chapters_codec);
		levels_.WriteTo(ref output, _repeated_levels_codec);
		if (weapons_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Weapons);
		}
		if (roles_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Roles);
		}
		conditionTasks_.WriteTo(ref output, _repeated_conditionTasks_codec);
		groupFormations_.WriteTo(ref output, _repeated_groupFormations_codec);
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
		num += chapters_.CalculateSize(_repeated_chapters_codec);
		num += levels_.CalculateSize(_repeated_levels_codec);
		if (weapons_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Weapons);
		}
		if (roles_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Roles);
		}
		num += conditionTasks_.CalculateSize(_repeated_conditionTasks_codec);
		num += groupFormations_.CalculateSize(_repeated_groupFormations_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballActivityData other)
	{
		if (other == null)
		{
			return;
		}
		chapters_.Add((IEnumerable<PinballChapterData>)other.chapters_);
		levels_.Add((IEnumerable<PinballLevelData>)other.levels_);
		if (other.weapons_ != null)
		{
			if (weapons_ == null)
			{
				Weapons = new PinballWeapons();
			}
			Weapons.MergeFrom(other.Weapons);
		}
		if (other.roles_ != null)
		{
			if (roles_ == null)
			{
				Roles = new PinballRoles();
			}
			Roles.MergeFrom(other.Roles);
		}
		conditionTasks_.Add((IEnumerable<ConditionTask>)other.conditionTasks_);
		groupFormations_.Add((IEnumerable<GroupFormation>)other.groupFormations_);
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
				chapters_.AddEntriesFrom(ref input, _repeated_chapters_codec);
				break;
			case 18u:
				levels_.AddEntriesFrom(ref input, _repeated_levels_codec);
				break;
			case 26u:
				if (weapons_ == null)
				{
					Weapons = new PinballWeapons();
				}
				input.ReadMessage((IMessage)(object)Weapons);
				break;
			case 34u:
				if (roles_ == null)
				{
					Roles = new PinballRoles();
				}
				input.ReadMessage((IMessage)(object)Roles);
				break;
			case 42u:
				conditionTasks_.AddEntriesFrom(ref input, _repeated_conditionTasks_codec);
				break;
			case 50u:
				groupFormations_.AddEntriesFrom(ref input, _repeated_groupFormations_codec);
				break;
			}
		}
	}
}
