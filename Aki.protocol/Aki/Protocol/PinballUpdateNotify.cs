using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PinballUpdateNotify)]
public sealed class PinballUpdateNotify : IMessage<PinballUpdateNotify>, IMessage, IEquatable<PinballUpdateNotify>, IDeepCloneable<PinballUpdateNotify>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		ConditionTask = 7,
		LevelData = 14,
		NewWeapon = 5,
		NewRole = 2,
		GroupFormation = 4
	}

	private UnknownFieldSet _unknownFields;

	public const int ConditionTaskFieldNumber = 7;

	public const int LevelDataFieldNumber = 14;

	public const int NewWeaponFieldNumber = 5;

	public const int NewRoleFieldNumber = 2;

	public const int GroupFormationFieldNumber = 4;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionTask ConditionTask
	{
		get
		{
			if (dataCase_ != DataOneofCase.ConditionTask)
			{
				return null;
			}
			return (ConditionTask)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ConditionTask : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballLevelData LevelData
	{
		get
		{
			if (dataCase_ != DataOneofCase.LevelData)
			{
				return null;
			}
			return (PinballLevelData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.LevelData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballWeapons NewWeapon
	{
		get
		{
			if (dataCase_ != DataOneofCase.NewWeapon)
			{
				return null;
			}
			return (PinballWeapons)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.NewWeapon : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballRoles NewRole
	{
		get
		{
			if (dataCase_ != DataOneofCase.NewRole)
			{
				return null;
			}
			return (PinballRoles)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.NewRole : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GroupFormation GroupFormation
	{
		get
		{
			if (dataCase_ != DataOneofCase.GroupFormation)
			{
				return null;
			}
			return (GroupFormation)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.GroupFormation : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static PinballUpdateNotify Create()
	{
		return new PinballUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballUpdateNotify(PinballUpdateNotify other)
		: this()
	{
		switch (other.DataCase)
		{
		case DataOneofCase.ConditionTask:
			ConditionTask = other.ConditionTask.Clone();
			break;
		case DataOneofCase.LevelData:
			LevelData = other.LevelData.Clone();
			break;
		case DataOneofCase.NewWeapon:
			NewWeapon = other.NewWeapon.Clone();
			break;
		case DataOneofCase.NewRole:
			NewRole = other.NewRole.Clone();
			break;
		case DataOneofCase.GroupFormation:
			GroupFormation = other.GroupFormation.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballUpdateNotify Clone()
	{
		return new PinballUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ConditionTask, other.ConditionTask))
		{
			return false;
		}
		if (!object.Equals(LevelData, other.LevelData))
		{
			return false;
		}
		if (!object.Equals(NewWeapon, other.NewWeapon))
		{
			return false;
		}
		if (!object.Equals(NewRole, other.NewRole))
		{
			return false;
		}
		if (!object.Equals(GroupFormation, other.GroupFormation))
		{
			return false;
		}
		if (DataCase != other.DataCase)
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
		if (dataCase_ == DataOneofCase.ConditionTask)
		{
			num ^= ConditionTask.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.LevelData)
		{
			num ^= LevelData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.NewWeapon)
		{
			num ^= NewWeapon.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.NewRole)
		{
			num ^= NewRole.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.GroupFormation)
		{
			num ^= GroupFormation.GetHashCode();
		}
		num ^= (int)dataCase_;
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
		if (dataCase_ == DataOneofCase.NewRole)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)NewRole);
		}
		if (dataCase_ == DataOneofCase.GroupFormation)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)GroupFormation);
		}
		if (dataCase_ == DataOneofCase.NewWeapon)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)NewWeapon);
		}
		if (dataCase_ == DataOneofCase.ConditionTask)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)ConditionTask);
		}
		if (dataCase_ == DataOneofCase.LevelData)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)LevelData);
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
		if (dataCase_ == DataOneofCase.ConditionTask)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ConditionTask);
		}
		if (dataCase_ == DataOneofCase.LevelData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LevelData);
		}
		if (dataCase_ == DataOneofCase.NewWeapon)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewWeapon);
		}
		if (dataCase_ == DataOneofCase.NewRole)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewRole);
		}
		if (dataCase_ == DataOneofCase.GroupFormation)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GroupFormation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.ConditionTask:
			if (ConditionTask == null)
			{
				ConditionTask = new ConditionTask();
			}
			ConditionTask.MergeFrom(other.ConditionTask);
			break;
		case DataOneofCase.LevelData:
			if (LevelData == null)
			{
				LevelData = new PinballLevelData();
			}
			LevelData.MergeFrom(other.LevelData);
			break;
		case DataOneofCase.NewWeapon:
			if (NewWeapon == null)
			{
				NewWeapon = new PinballWeapons();
			}
			NewWeapon.MergeFrom(other.NewWeapon);
			break;
		case DataOneofCase.NewRole:
			if (NewRole == null)
			{
				NewRole = new PinballRoles();
			}
			NewRole.MergeFrom(other.NewRole);
			break;
		case DataOneofCase.GroupFormation:
			if (GroupFormation == null)
			{
				GroupFormation = new GroupFormation();
			}
			GroupFormation.MergeFrom(other.GroupFormation);
			break;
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
			case 18u:
			{
				PinballRoles pinballRoles = new PinballRoles();
				if (dataCase_ == DataOneofCase.NewRole)
				{
					pinballRoles.MergeFrom(NewRole);
				}
				input.ReadMessage((IMessage)(object)pinballRoles);
				NewRole = pinballRoles;
				break;
			}
			case 34u:
			{
				GroupFormation groupFormation = new GroupFormation();
				if (dataCase_ == DataOneofCase.GroupFormation)
				{
					groupFormation.MergeFrom(GroupFormation);
				}
				input.ReadMessage((IMessage)(object)groupFormation);
				GroupFormation = groupFormation;
				break;
			}
			case 42u:
			{
				PinballWeapons pinballWeapons = new PinballWeapons();
				if (dataCase_ == DataOneofCase.NewWeapon)
				{
					pinballWeapons.MergeFrom(NewWeapon);
				}
				input.ReadMessage((IMessage)(object)pinballWeapons);
				NewWeapon = pinballWeapons;
				break;
			}
			case 58u:
			{
				ConditionTask conditionTask = new ConditionTask();
				if (dataCase_ == DataOneofCase.ConditionTask)
				{
					conditionTask.MergeFrom(ConditionTask);
				}
				input.ReadMessage((IMessage)(object)conditionTask);
				ConditionTask = conditionTask;
				break;
			}
			case 114u:
			{
				PinballLevelData pinballLevelData = new PinballLevelData();
				if (dataCase_ == DataOneofCase.LevelData)
				{
					pinballLevelData.MergeFrom(LevelData);
				}
				input.ReadMessage((IMessage)(object)pinballLevelData);
				LevelData = pinballLevelData;
				break;
			}
			}
		}
	}
}
