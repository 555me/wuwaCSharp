using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CombineEntityInfoPb : IMessage<CombineEntityInfoPb>, IMessage, IEquatable<CombineEntityInfoPb>, IDeepCloneable<CombineEntityInfoPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CombinePartInfoListFieldNumber = 1;

	private static readonly FieldCodec<CombinePartInfo> _repeated_combinePartInfoList_codec = FieldCodec.ForMessage<CombinePartInfo>(10u, CombinePartInfo.Parser);

	private readonly RepeatedField<CombinePartInfo> combinePartInfoList_ = new RepeatedField<CombinePartInfo>();

	public const int TargetEntityIdFieldNumber = 2;

	private long targetEntityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CombinePartInfo> CombinePartInfoList => combinePartInfoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TargetEntityId
	{
		get
		{
			return targetEntityId_;
		}
		set
		{
			targetEntityId_ = value;
		}
	}

	public static CombineEntityInfoPb Create()
	{
		return new CombineEntityInfoPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombineEntityInfoPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombineEntityInfoPb(CombineEntityInfoPb other)
		: this()
	{
		combinePartInfoList_ = other.combinePartInfoList_.Clone();
		targetEntityId_ = other.targetEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombineEntityInfoPb Clone()
	{
		return new CombineEntityInfoPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CombineEntityInfoPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombineEntityInfoPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!combinePartInfoList_.Equals(other.combinePartInfoList_))
		{
			return false;
		}
		if (TargetEntityId != other.TargetEntityId)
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
		num ^= ((object)combinePartInfoList_).GetHashCode();
		if (TargetEntityId != 0L)
		{
			num ^= TargetEntityId.GetHashCode();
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
		combinePartInfoList_.WriteTo(ref output, _repeated_combinePartInfoList_codec);
		if (TargetEntityId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(TargetEntityId);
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
		num += combinePartInfoList_.CalculateSize(_repeated_combinePartInfoList_codec);
		if (TargetEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombineEntityInfoPb other)
	{
		if (other != null)
		{
			combinePartInfoList_.Add((IEnumerable<CombinePartInfo>)other.combinePartInfoList_);
			if (other.TargetEntityId != 0L)
			{
				TargetEntityId = other.TargetEntityId;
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
			case 10u:
				combinePartInfoList_.AddEntriesFrom(ref input, _repeated_combinePartInfoList_codec);
				break;
			case 16u:
				TargetEntityId = input.ReadInt64();
				break;
			}
		}
	}
}
