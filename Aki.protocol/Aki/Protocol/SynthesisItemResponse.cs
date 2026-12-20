using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SynthesisItemResponse)]
public sealed class SynthesisItemResponse : IMessage<SynthesisItemResponse>, IMessage, IEquatable<SynthesisItemResponse>, IDeepCloneable<SynthesisItemResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 13;

	private ErrorCode code_;

	public const int IdFieldNumber = 5;

	private int id_;

	public const int ItemInfosFieldNumber = 11;

	private static readonly FieldCodec<SingleItemInfo> _repeated_itemInfos_codec = FieldCodec.ForMessage<SingleItemInfo>(90u, SingleItemInfo.Parser);

	private readonly RepeatedField<SingleItemInfo> itemInfos_ = new RepeatedField<SingleItemInfo>();

	public const int ActiveSkillTypeFieldNumber = 7;

	private int activeSkillType_;

	public const int ExtraItemInfosFieldNumber = 6;

	private static readonly FieldCodec<SingleItemInfo> _repeated_extraItemInfos_codec = FieldCodec.ForMessage<SingleItemInfo>(50u, SingleItemInfo.Parser);

	private readonly RepeatedField<SingleItemInfo> extraItemInfos_ = new RepeatedField<SingleItemInfo>();

	public const int RoleIdFieldNumber = 12;

	private int roleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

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
	public RepeatedField<SingleItemInfo> ItemInfos => itemInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActiveSkillType
	{
		get
		{
			return activeSkillType_;
		}
		set
		{
			activeSkillType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SingleItemInfo> ExtraItemInfos => extraItemInfos_;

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

	public static SynthesisItemResponse Create()
	{
		return new SynthesisItemResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisItemResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisItemResponse(SynthesisItemResponse other)
		: this()
	{
		code_ = other.code_;
		id_ = other.id_;
		itemInfos_ = other.itemInfos_.Clone();
		activeSkillType_ = other.activeSkillType_;
		extraItemInfos_ = other.extraItemInfos_.Clone();
		roleId_ = other.roleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisItemResponse Clone()
	{
		return new SynthesisItemResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SynthesisItemResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SynthesisItemResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (!itemInfos_.Equals(other.itemInfos_))
		{
			return false;
		}
		if (ActiveSkillType != other.ActiveSkillType)
		{
			return false;
		}
		if (!extraItemInfos_.Equals(other.extraItemInfos_))
		{
			return false;
		}
		if (RoleId != other.RoleId)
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= ((object)itemInfos_).GetHashCode();
		if (ActiveSkillType != 0)
		{
			num ^= ActiveSkillType.GetHashCode();
		}
		num ^= ((object)extraItemInfos_).GetHashCode();
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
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
			output.WriteRawTag((byte)40);
			output.WriteInt32(Id);
		}
		extraItemInfos_.WriteTo(ref output, _repeated_extraItemInfos_codec);
		if (ActiveSkillType != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ActiveSkillType);
		}
		itemInfos_.WriteTo(ref output, _repeated_itemInfos_codec);
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(RoleId);
		}
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)Code);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += itemInfos_.CalculateSize(_repeated_itemInfos_codec);
		if (ActiveSkillType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActiveSkillType);
		}
		num += extraItemInfos_.CalculateSize(_repeated_extraItemInfos_codec);
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SynthesisItemResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			itemInfos_.Add((IEnumerable<SingleItemInfo>)other.itemInfos_);
			if (other.ActiveSkillType != 0)
			{
				ActiveSkillType = other.ActiveSkillType;
			}
			extraItemInfos_.Add((IEnumerable<SingleItemInfo>)other.extraItemInfos_);
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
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
				Id = input.ReadInt32();
				break;
			case 50u:
				extraItemInfos_.AddEntriesFrom(ref input, _repeated_extraItemInfos_codec);
				break;
			case 56u:
				ActiveSkillType = input.ReadInt32();
				break;
			case 90u:
				itemInfos_.AddEntriesFrom(ref input, _repeated_itemInfos_codec);
				break;
			case 96u:
				RoleId = input.ReadInt32();
				break;
			case 104u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
