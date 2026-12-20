using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleFavorAcceptQuestRequest)]
public sealed class RoleFavorAcceptQuestRequest : IMessage<RoleFavorAcceptQuestRequest>, IMessage, IEquatable<RoleFavorAcceptQuestRequest>, IDeepCloneable<RoleFavorAcceptQuestRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 3;

	private int roleId_;

	public const int QuestTypeFieldNumber = 15;

	private FavorQuestType questType_;

	public const int ChapterFieldNumber = 6;

	private int chapter_;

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
	public FavorQuestType QuestType
	{
		get
		{
			return questType_;
		}
		set
		{
			questType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Chapter
	{
		get
		{
			return chapter_;
		}
		set
		{
			chapter_ = value;
		}
	}

	public static RoleFavorAcceptQuestRequest Create()
	{
		return new RoleFavorAcceptQuestRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorAcceptQuestRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorAcceptQuestRequest(RoleFavorAcceptQuestRequest other)
		: this()
	{
		roleId_ = other.roleId_;
		questType_ = other.questType_;
		chapter_ = other.chapter_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorAcceptQuestRequest Clone()
	{
		return new RoleFavorAcceptQuestRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleFavorAcceptQuestRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleFavorAcceptQuestRequest other)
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
		if (QuestType != other.QuestType)
		{
			return false;
		}
		if (Chapter != other.Chapter)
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
		if (QuestType != FavorQuestType.Talk)
		{
			num ^= QuestType.GetHashCode();
		}
		if (Chapter != 0)
		{
			num ^= Chapter.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RoleId);
		}
		if (Chapter != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Chapter);
		}
		if (QuestType != FavorQuestType.Talk)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)QuestType);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (QuestType != FavorQuestType.Talk)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)QuestType);
		}
		if (Chapter != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Chapter);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleFavorAcceptQuestRequest other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.QuestType != FavorQuestType.Talk)
			{
				QuestType = other.QuestType;
			}
			if (other.Chapter != 0)
			{
				Chapter = other.Chapter;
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
			case 24u:
				RoleId = input.ReadInt32();
				break;
			case 48u:
				Chapter = input.ReadInt32();
				break;
			case 120u:
				QuestType = (FavorQuestType)input.ReadEnum();
				break;
			}
		}
	}
}
