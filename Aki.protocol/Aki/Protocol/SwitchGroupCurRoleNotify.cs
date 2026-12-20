using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SwitchGroupCurRoleNotify)]
public sealed class SwitchGroupCurRoleNotify : IMessage<SwitchGroupCurRoleNotify>, IMessage, IEquatable<SwitchGroupCurRoleNotify>, IDeepCloneable<SwitchGroupCurRoleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 13;

	private int playerId_;

	public const int GroupFieldNumber = 14;

	private ESceneRolesGroup group_;

	public const int CurRoleIdFieldNumber = 5;

	private int curRoleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ESceneRolesGroup Group
	{
		get
		{
			return group_;
		}
		set
		{
			group_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurRoleId
	{
		get
		{
			return curRoleId_;
		}
		set
		{
			curRoleId_ = value;
		}
	}

	public static SwitchGroupCurRoleNotify Create()
	{
		return new SwitchGroupCurRoleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchGroupCurRoleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchGroupCurRoleNotify(SwitchGroupCurRoleNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		group_ = other.group_;
		curRoleId_ = other.curRoleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchGroupCurRoleNotify Clone()
	{
		return new SwitchGroupCurRoleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SwitchGroupCurRoleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SwitchGroupCurRoleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (Group != other.Group)
		{
			return false;
		}
		if (CurRoleId != other.CurRoleId)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (Group != ESceneRolesGroup.GroupNone)
		{
			num ^= Group.GetHashCode();
		}
		if (CurRoleId != 0)
		{
			num ^= CurRoleId.GetHashCode();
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
		if (CurRoleId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(CurRoleId);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(PlayerId);
		}
		if (Group != ESceneRolesGroup.GroupNone)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)Group);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (Group != ESceneRolesGroup.GroupNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Group);
		}
		if (CurRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurRoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SwitchGroupCurRoleNotify other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.Group != ESceneRolesGroup.GroupNone)
			{
				Group = other.Group;
			}
			if (other.CurRoleId != 0)
			{
				CurRoleId = other.CurRoleId;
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
				CurRoleId = input.ReadInt32();
				break;
			case 104u:
				PlayerId = input.ReadInt32();
				break;
			case 112u:
				Group = (ESceneRolesGroup)input.ReadEnum();
				break;
			}
		}
	}
}
