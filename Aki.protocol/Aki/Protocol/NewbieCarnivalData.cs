using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewbieCarnivalData : IMessage<NewbieCarnivalData>, IMessage, IEquatable<NewbieCarnivalData>, IDeepCloneable<NewbieCarnivalData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int ActivityTaskDataFieldNumber = 2;

	private ActivityTaskData activityTaskData_;

	public const int JumpTaskIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_jumpTaskIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> jumpTaskIds_ = new RepeatedField<int>();

	public const int JumpTaskCondInfosFieldNumber = 4;

	private static readonly FieldCodec<JumpTaskCondInfo> _repeated_jumpTaskCondInfos_codec = FieldCodec.ForMessage<JumpTaskCondInfo>(34u, JumpTaskCondInfo.Parser);

	private readonly RepeatedField<JumpTaskCondInfo> jumpTaskCondInfos_ = new RepeatedField<JumpTaskCondInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityTaskData ActivityTaskData
	{
		get
		{
			return activityTaskData_;
		}
		set
		{
			activityTaskData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> JumpTaskIds => jumpTaskIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JumpTaskCondInfo> JumpTaskCondInfos => jumpTaskCondInfos_;

	public static NewbieCarnivalData Create()
	{
		return new NewbieCarnivalData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieCarnivalData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieCarnivalData(NewbieCarnivalData other)
		: this()
	{
		roleId_ = other.roleId_;
		activityTaskData_ = ((other.activityTaskData_ != null) ? other.activityTaskData_.Clone() : null);
		jumpTaskIds_ = other.jumpTaskIds_.Clone();
		jumpTaskCondInfos_ = other.jumpTaskCondInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieCarnivalData Clone()
	{
		return new NewbieCarnivalData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewbieCarnivalData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewbieCarnivalData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (!object.Equals(ActivityTaskData, other.ActivityTaskData))
		{
			return false;
		}
		if (!jumpTaskIds_.Equals(other.jumpTaskIds_))
		{
			return false;
		}
		if (!jumpTaskCondInfos_.Equals(other.jumpTaskCondInfos_))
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
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (activityTaskData_ != null)
		{
			num ^= ActivityTaskData.GetHashCode();
		}
		num ^= ((object)jumpTaskIds_).GetHashCode();
		num ^= ((object)jumpTaskCondInfos_).GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleId);
		}
		if (activityTaskData_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)ActivityTaskData);
		}
		jumpTaskIds_.WriteTo(ref output, _repeated_jumpTaskIds_codec);
		jumpTaskCondInfos_.WriteTo(ref output, _repeated_jumpTaskCondInfos_codec);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (activityTaskData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivityTaskData);
		}
		num += jumpTaskIds_.CalculateSize(_repeated_jumpTaskIds_codec);
		num += jumpTaskCondInfos_.CalculateSize(_repeated_jumpTaskCondInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewbieCarnivalData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoleId != 0)
		{
			RoleId = other.RoleId;
		}
		if (other.activityTaskData_ != null)
		{
			if (activityTaskData_ == null)
			{
				ActivityTaskData = new ActivityTaskData();
			}
			ActivityTaskData.MergeFrom(other.ActivityTaskData);
		}
		jumpTaskIds_.Add((IEnumerable<int>)other.jumpTaskIds_);
		jumpTaskCondInfos_.Add((IEnumerable<JumpTaskCondInfo>)other.jumpTaskCondInfos_);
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
			case 8u:
				RoleId = input.ReadInt32();
				break;
			case 18u:
				if (activityTaskData_ == null)
				{
					ActivityTaskData = new ActivityTaskData();
				}
				input.ReadMessage((IMessage)(object)ActivityTaskData);
				break;
			case 24u:
			case 26u:
				jumpTaskIds_.AddEntriesFrom(ref input, _repeated_jumpTaskIds_codec);
				break;
			case 34u:
				jumpTaskCondInfos_.AddEntriesFrom(ref input, _repeated_jumpTaskCondInfos_codec);
				break;
			}
		}
	}
}
