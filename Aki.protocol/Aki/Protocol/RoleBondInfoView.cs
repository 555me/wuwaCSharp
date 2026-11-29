using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleBondInfoView : IMessage<RoleBondInfoView>, IMessage, IEquatable<RoleBondInfoView>, IDeepCloneable<RoleBondInfoView>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ParentIdFieldNumber = 1;

	private int parentId_;

	public const int OldStarFieldNumber = 2;

	private int oldStar_;

	public const int NewStarFieldNumber = 3;

	private int newStar_;

	public const int OldRoleBondInfosFieldNumber = 4;

	private static readonly FieldCodec<RoleBondInfo> _repeated_oldRoleBondInfos_codec = FieldCodec.ForMessage<RoleBondInfo>(34u, RoleBondInfo.Parser);

	private readonly RepeatedField<RoleBondInfo> oldRoleBondInfos_ = new RepeatedField<RoleBondInfo>();

	public const int RoleIdOrTrialRoleIdFieldNumber = 5;

	private int roleIdOrTrialRoleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ParentId
	{
		get
		{
			return parentId_;
		}
		set
		{
			parentId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OldStar
	{
		get
		{
			return oldStar_;
		}
		set
		{
			oldStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NewStar
	{
		get
		{
			return newStar_;
		}
		set
		{
			newStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleBondInfo> OldRoleBondInfos => oldRoleBondInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleIdOrTrialRoleId
	{
		get
		{
			return roleIdOrTrialRoleId_;
		}
		set
		{
			roleIdOrTrialRoleId_ = value;
		}
	}

	public static RoleBondInfoView Create()
	{
		return new RoleBondInfoView();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleBondInfoView()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleBondInfoView(RoleBondInfoView other)
		: this()
	{
		parentId_ = other.parentId_;
		oldStar_ = other.oldStar_;
		newStar_ = other.newStar_;
		oldRoleBondInfos_ = other.oldRoleBondInfos_.Clone();
		roleIdOrTrialRoleId_ = other.roleIdOrTrialRoleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleBondInfoView Clone()
	{
		return new RoleBondInfoView(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleBondInfoView);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleBondInfoView other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ParentId != other.ParentId)
		{
			return false;
		}
		if (OldStar != other.OldStar)
		{
			return false;
		}
		if (NewStar != other.NewStar)
		{
			return false;
		}
		if (!oldRoleBondInfos_.Equals(other.oldRoleBondInfos_))
		{
			return false;
		}
		if (RoleIdOrTrialRoleId != other.RoleIdOrTrialRoleId)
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
		if (ParentId != 0)
		{
			num ^= ParentId.GetHashCode();
		}
		if (OldStar != 0)
		{
			num ^= OldStar.GetHashCode();
		}
		if (NewStar != 0)
		{
			num ^= NewStar.GetHashCode();
		}
		num ^= ((object)oldRoleBondInfos_).GetHashCode();
		if (RoleIdOrTrialRoleId != 0)
		{
			num ^= RoleIdOrTrialRoleId.GetHashCode();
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
		if (ParentId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ParentId);
		}
		if (OldStar != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(OldStar);
		}
		if (NewStar != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(NewStar);
		}
		oldRoleBondInfos_.WriteTo(ref output, _repeated_oldRoleBondInfos_codec);
		if (RoleIdOrTrialRoleId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(RoleIdOrTrialRoleId);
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
		if (ParentId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ParentId);
		}
		if (OldStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OldStar);
		}
		if (NewStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewStar);
		}
		num += oldRoleBondInfos_.CalculateSize(_repeated_oldRoleBondInfos_codec);
		if (RoleIdOrTrialRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleIdOrTrialRoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleBondInfoView other)
	{
		if (other != null)
		{
			if (other.ParentId != 0)
			{
				ParentId = other.ParentId;
			}
			if (other.OldStar != 0)
			{
				OldStar = other.OldStar;
			}
			if (other.NewStar != 0)
			{
				NewStar = other.NewStar;
			}
			oldRoleBondInfos_.Add((IEnumerable<RoleBondInfo>)other.oldRoleBondInfos_);
			if (other.RoleIdOrTrialRoleId != 0)
			{
				RoleIdOrTrialRoleId = other.RoleIdOrTrialRoleId;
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
				ParentId = input.ReadInt32();
				break;
			case 16u:
				OldStar = input.ReadInt32();
				break;
			case 24u:
				NewStar = input.ReadInt32();
				break;
			case 34u:
				oldRoleBondInfos_.AddEntriesFrom(ref input, _repeated_oldRoleBondInfos_codec);
				break;
			case 40u:
				RoleIdOrTrialRoleId = input.ReadInt32();
				break;
			}
		}
	}
}
