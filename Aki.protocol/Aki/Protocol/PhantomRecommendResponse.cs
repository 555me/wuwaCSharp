using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomRecommendResponse)]
public sealed class PhantomRecommendResponse : IMessage<PhantomRecommendResponse>, IMessage, IEquatable<PhantomRecommendResponse>, IDeepCloneable<PhantomRecommendResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 10;

	private ErrorCode errorCode_;

	public const int RoleIdFieldNumber = 8;

	private int roleId_;

	public const int MonsterIdListFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_monsterIdList_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> monsterIdList_ = new RepeatedField<int>();

	public const int MainPropIdFieldNumber = 11;

	private int mainPropId_;

	public const int FetterGroupIdFieldNumber = 9;

	private int fetterGroupId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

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
	public RepeatedField<int> MonsterIdList => monsterIdList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MainPropId
	{
		get
		{
			return mainPropId_;
		}
		set
		{
			mainPropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FetterGroupId
	{
		get
		{
			return fetterGroupId_;
		}
		set
		{
			fetterGroupId_ = value;
		}
	}

	public static PhantomRecommendResponse Create()
	{
		return new PhantomRecommendResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomRecommendResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomRecommendResponse(PhantomRecommendResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		roleId_ = other.roleId_;
		monsterIdList_ = other.monsterIdList_.Clone();
		mainPropId_ = other.mainPropId_;
		fetterGroupId_ = other.fetterGroupId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomRecommendResponse Clone()
	{
		return new PhantomRecommendResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomRecommendResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomRecommendResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (!monsterIdList_.Equals(other.monsterIdList_))
		{
			return false;
		}
		if (MainPropId != other.MainPropId)
		{
			return false;
		}
		if (FetterGroupId != other.FetterGroupId)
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		num ^= ((object)monsterIdList_).GetHashCode();
		if (MainPropId != 0)
		{
			num ^= MainPropId.GetHashCode();
		}
		if (FetterGroupId != 0)
		{
			num ^= FetterGroupId.GetHashCode();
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
			output.WriteRawTag((byte)64);
			output.WriteInt32(RoleId);
		}
		if (FetterGroupId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(FetterGroupId);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)ErrorCode);
		}
		if (MainPropId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(MainPropId);
		}
		monsterIdList_.WriteTo(ref output, _repeated_monsterIdList_codec);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		num += monsterIdList_.CalculateSize(_repeated_monsterIdList_codec);
		if (MainPropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MainPropId);
		}
		if (FetterGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FetterGroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomRecommendResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			monsterIdList_.Add((IEnumerable<int>)other.monsterIdList_);
			if (other.MainPropId != 0)
			{
				MainPropId = other.MainPropId;
			}
			if (other.FetterGroupId != 0)
			{
				FetterGroupId = other.FetterGroupId;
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
			case 64u:
				RoleId = input.ReadInt32();
				break;
			case 72u:
				FetterGroupId = input.ReadInt32();
				break;
			case 80u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 88u:
				MainPropId = input.ReadInt32();
				break;
			case 104u:
			case 106u:
				monsterIdList_.AddEntriesFrom(ref input, _repeated_monsterIdList_codec);
				break;
			}
		}
	}
}
