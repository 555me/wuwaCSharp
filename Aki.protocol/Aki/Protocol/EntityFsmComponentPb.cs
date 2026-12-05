using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EntityFsmComponentPb : IMessage<EntityFsmComponentPb>, IMessage, IEquatable<EntityFsmComponentPb>, IDeepCloneable<EntityFsmComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FsmsFieldNumber = 1;

	private static readonly FieldCodec<DFsm> _repeated_fsms_codec = FieldCodec.ForMessage<DFsm>(10u, DFsm.Parser);

	private readonly RepeatedField<DFsm> fsms_ = new RepeatedField<DFsm>();

	public const int HashCodeFieldNumber = 2;

	private int hashCode_;

	public const int CommonHashCodeFieldNumber = 3;

	private int commonHashCode_;

	public const int BlackBoardFieldNumber = 4;

	private static readonly FieldCodec<DFsmBlackBoard> _repeated_blackBoard_codec = FieldCodec.ForMessage<DFsmBlackBoard>(34u, DFsmBlackBoard.Parser);

	private readonly RepeatedField<DFsmBlackBoard> blackBoard_ = new RepeatedField<DFsmBlackBoard>();

	public const int FsmCustomBlackboardDatasFieldNumber = 5;

	private FsmCustomBlackboardDatas fsmCustomBlackboardDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DFsm> Fsms => fsms_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HashCode
	{
		get
		{
			return hashCode_;
		}
		set
		{
			hashCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CommonHashCode
	{
		get
		{
			return commonHashCode_;
		}
		set
		{
			commonHashCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DFsmBlackBoard> BlackBoard => blackBoard_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmCustomBlackboardDatas FsmCustomBlackboardDatas
	{
		get
		{
			return fsmCustomBlackboardDatas_;
		}
		set
		{
			fsmCustomBlackboardDatas_ = value;
		}
	}

	public static EntityFsmComponentPb Create()
	{
		return new EntityFsmComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityFsmComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityFsmComponentPb(EntityFsmComponentPb other)
		: this()
	{
		fsms_ = other.fsms_.Clone();
		hashCode_ = other.hashCode_;
		commonHashCode_ = other.commonHashCode_;
		blackBoard_ = other.blackBoard_.Clone();
		fsmCustomBlackboardDatas_ = ((other.fsmCustomBlackboardDatas_ != null) ? other.fsmCustomBlackboardDatas_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityFsmComponentPb Clone()
	{
		return new EntityFsmComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityFsmComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityFsmComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!fsms_.Equals(other.fsms_))
		{
			return false;
		}
		if (HashCode != other.HashCode)
		{
			return false;
		}
		if (CommonHashCode != other.CommonHashCode)
		{
			return false;
		}
		if (!blackBoard_.Equals(other.blackBoard_))
		{
			return false;
		}
		if (!object.Equals(FsmCustomBlackboardDatas, other.FsmCustomBlackboardDatas))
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
		num ^= ((object)fsms_).GetHashCode();
		if (HashCode != 0)
		{
			num ^= HashCode.GetHashCode();
		}
		if (CommonHashCode != 0)
		{
			num ^= CommonHashCode.GetHashCode();
		}
		num ^= ((object)blackBoard_).GetHashCode();
		if (fsmCustomBlackboardDatas_ != null)
		{
			num ^= FsmCustomBlackboardDatas.GetHashCode();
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
		fsms_.WriteTo(ref output, _repeated_fsms_codec);
		if (HashCode != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(HashCode);
		}
		if (CommonHashCode != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CommonHashCode);
		}
		blackBoard_.WriteTo(ref output, _repeated_blackBoard_codec);
		if (fsmCustomBlackboardDatas_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)FsmCustomBlackboardDatas);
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
		num += fsms_.CalculateSize(_repeated_fsms_codec);
		if (HashCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HashCode);
		}
		if (CommonHashCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CommonHashCode);
		}
		num += blackBoard_.CalculateSize(_repeated_blackBoard_codec);
		if (fsmCustomBlackboardDatas_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmCustomBlackboardDatas);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityFsmComponentPb other)
	{
		if (other == null)
		{
			return;
		}
		fsms_.Add((IEnumerable<DFsm>)other.fsms_);
		if (other.HashCode != 0)
		{
			HashCode = other.HashCode;
		}
		if (other.CommonHashCode != 0)
		{
			CommonHashCode = other.CommonHashCode;
		}
		blackBoard_.Add((IEnumerable<DFsmBlackBoard>)other.blackBoard_);
		if (other.fsmCustomBlackboardDatas_ != null)
		{
			if (fsmCustomBlackboardDatas_ == null)
			{
				FsmCustomBlackboardDatas = new FsmCustomBlackboardDatas();
			}
			FsmCustomBlackboardDatas.MergeFrom(other.FsmCustomBlackboardDatas);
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
			case 10u:
				fsms_.AddEntriesFrom(ref input, _repeated_fsms_codec);
				break;
			case 16u:
				HashCode = input.ReadInt32();
				break;
			case 24u:
				CommonHashCode = input.ReadInt32();
				break;
			case 34u:
				blackBoard_.AddEntriesFrom(ref input, _repeated_blackBoard_codec);
				break;
			case 42u:
				if (fsmCustomBlackboardDatas_ == null)
				{
					FsmCustomBlackboardDatas = new FsmCustomBlackboardDatas();
				}
				input.ReadMessage((IMessage)(object)FsmCustomBlackboardDatas);
				break;
			}
		}
	}
}
