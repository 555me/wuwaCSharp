using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomPutOnResponse)]
public sealed class PhantomPutOnResponse : IMessage<PhantomPutOnResponse>, IMessage, IEquatable<PhantomPutOnResponse>, IDeepCloneable<PhantomPutOnResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 8;

	private ErrorCode errorCode_;

	public const int EquipInfoListFieldNumber = 7;

	private static readonly FieldCodec<RolePhantomEquipInfo> _repeated_equipInfoList_codec = FieldCodec.ForMessage<RolePhantomEquipInfo>(58u, RolePhantomEquipInfo.Parser);

	private readonly RepeatedField<RolePhantomEquipInfo> equipInfoList_ = new RepeatedField<RolePhantomEquipInfo>();

	public const int StackSplitInfosFieldNumber = 15;

	private static readonly FieldCodec<PhantomStackSplitInfo> _repeated_stackSplitInfos_codec = FieldCodec.ForMessage<PhantomStackSplitInfo>(122u, PhantomStackSplitInfo.Parser);

	private readonly RepeatedField<PhantomStackSplitInfo> stackSplitInfos_ = new RepeatedField<PhantomStackSplitInfo>();

	public const int StackMergeInfosFieldNumber = 13;

	private static readonly FieldCodec<PhantomStackMergeInfo> _repeated_stackMergeInfos_codec = FieldCodec.ForMessage<PhantomStackMergeInfo>(106u, PhantomStackMergeInfo.Parser);

	private readonly RepeatedField<PhantomStackMergeInfo> stackMergeInfos_ = new RepeatedField<PhantomStackMergeInfo>();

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
	public RepeatedField<RolePhantomEquipInfo> EquipInfoList => equipInfoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomStackSplitInfo> StackSplitInfos => stackSplitInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomStackMergeInfo> StackMergeInfos => stackMergeInfos_;

	public static PhantomPutOnResponse Create()
	{
		return new PhantomPutOnResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomPutOnResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomPutOnResponse(PhantomPutOnResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		equipInfoList_ = other.equipInfoList_.Clone();
		stackSplitInfos_ = other.stackSplitInfos_.Clone();
		stackMergeInfos_ = other.stackMergeInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomPutOnResponse Clone()
	{
		return new PhantomPutOnResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomPutOnResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomPutOnResponse other)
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
		if (!equipInfoList_.Equals(other.equipInfoList_))
		{
			return false;
		}
		if (!stackSplitInfos_.Equals(other.stackSplitInfos_))
		{
			return false;
		}
		if (!stackMergeInfos_.Equals(other.stackMergeInfos_))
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
		num ^= ((object)equipInfoList_).GetHashCode();
		num ^= ((object)stackSplitInfos_).GetHashCode();
		num ^= ((object)stackMergeInfos_).GetHashCode();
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
		equipInfoList_.WriteTo(ref output, _repeated_equipInfoList_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)ErrorCode);
		}
		stackMergeInfos_.WriteTo(ref output, _repeated_stackMergeInfos_codec);
		stackSplitInfos_.WriteTo(ref output, _repeated_stackSplitInfos_codec);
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
		num += equipInfoList_.CalculateSize(_repeated_equipInfoList_codec);
		num += stackSplitInfos_.CalculateSize(_repeated_stackSplitInfos_codec);
		num += stackMergeInfos_.CalculateSize(_repeated_stackMergeInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomPutOnResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			equipInfoList_.Add((IEnumerable<RolePhantomEquipInfo>)other.equipInfoList_);
			stackSplitInfos_.Add((IEnumerable<PhantomStackSplitInfo>)other.stackSplitInfos_);
			stackMergeInfos_.Add((IEnumerable<PhantomStackMergeInfo>)other.stackMergeInfos_);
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
			case 58u:
				equipInfoList_.AddEntriesFrom(ref input, _repeated_equipInfoList_codec);
				break;
			case 64u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 106u:
				stackMergeInfos_.AddEntriesFrom(ref input, _repeated_stackMergeInfos_codec);
				break;
			case 122u:
				stackSplitInfos_.AddEntriesFrom(ref input, _repeated_stackSplitInfos_codec);
				break;
			}
		}
	}
}
