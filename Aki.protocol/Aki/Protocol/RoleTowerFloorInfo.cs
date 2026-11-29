using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerFloorInfo : IMessage<RoleTowerFloorInfo>, IMessage, IEquatable<RoleTowerFloorInfo>, IDeepCloneable<RoleTowerFloorInfo>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerFloorInfo> _parser = new MessageParser<RoleTowerFloorInfo>((Func<RoleTowerFloorInfo>)(() => new RoleTowerFloorInfo()));

	private UnknownFieldSet _unknownFields;

	public const int FloorIdFieldNumber = 1;

	private int floorId_;

	public const int FloorTypeFieldNumber = 2;

	private RoleTowerFloorType floorType_;

	public const int HasBranchFieldNumber = 3;

	private bool hasBranch_;

	public const int BranchInfosFieldNumber = 4;

	private static readonly FieldCodec<RoleTowerFloorBranchInfo> _repeated_branchInfos_codec = FieldCodec.ForMessage<RoleTowerFloorBranchInfo>(34u, RoleTowerFloorBranchInfo.Parser);

	private readonly RepeatedField<RoleTowerFloorBranchInfo> branchInfos_ = new RepeatedField<RoleTowerFloorBranchInfo>();

	public const int PassRemainTimeMsFieldNumber = 6;

	private long passRemainTimeMs_;

	public const int IsPassedFieldNumber = 7;

	private bool isPassed_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerFloorInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FloorId
	{
		get
		{
			return floorId_;
		}
		set
		{
			floorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerFloorType FloorType
	{
		get
		{
			return floorType_;
		}
		set
		{
			floorType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBranch
	{
		get
		{
			return hasBranch_;
		}
		set
		{
			hasBranch_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerFloorBranchInfo> BranchInfos => branchInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PassRemainTimeMs
	{
		get
		{
			return passRemainTimeMs_;
		}
		set
		{
			passRemainTimeMs_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsPassed
	{
		get
		{
			return isPassed_;
		}
		set
		{
			isPassed_ = value;
		}
	}

	public static RoleTowerFloorInfo Create()
	{
		return new RoleTowerFloorInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerFloorInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerFloorInfo(RoleTowerFloorInfo other)
		: this()
	{
		floorId_ = other.floorId_;
		floorType_ = other.floorType_;
		hasBranch_ = other.hasBranch_;
		branchInfos_ = other.branchInfos_.Clone();
		passRemainTimeMs_ = other.passRemainTimeMs_;
		isPassed_ = other.isPassed_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerFloorInfo Clone()
	{
		return new RoleTowerFloorInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerFloorInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerFloorInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FloorId != other.FloorId)
		{
			return false;
		}
		if (FloorType != other.FloorType)
		{
			return false;
		}
		if (HasBranch != other.HasBranch)
		{
			return false;
		}
		if (!branchInfos_.Equals(other.branchInfos_))
		{
			return false;
		}
		if (PassRemainTimeMs != other.PassRemainTimeMs)
		{
			return false;
		}
		if (IsPassed != other.IsPassed)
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
		if (FloorId != 0)
		{
			num ^= FloorId.GetHashCode();
		}
		if (FloorType != RoleTowerFloorType.Normal)
		{
			num ^= FloorType.GetHashCode();
		}
		if (HasBranch)
		{
			num ^= HasBranch.GetHashCode();
		}
		num ^= ((object)branchInfos_).GetHashCode();
		if (PassRemainTimeMs != 0L)
		{
			num ^= PassRemainTimeMs.GetHashCode();
		}
		if (IsPassed)
		{
			num ^= IsPassed.GetHashCode();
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
		if (FloorId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FloorId);
		}
		if (FloorType != RoleTowerFloorType.Normal)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)FloorType);
		}
		if (HasBranch)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(HasBranch);
		}
		branchInfos_.WriteTo(ref output, _repeated_branchInfos_codec);
		if (PassRemainTimeMs != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(PassRemainTimeMs);
		}
		if (IsPassed)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsPassed);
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
		if (FloorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FloorId);
		}
		if (FloorType != RoleTowerFloorType.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FloorType);
		}
		if (HasBranch)
		{
			num += 2;
		}
		num += branchInfos_.CalculateSize(_repeated_branchInfos_codec);
		if (PassRemainTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PassRemainTimeMs);
		}
		if (IsPassed)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerFloorInfo other)
	{
		if (other != null)
		{
			if (other.FloorId != 0)
			{
				FloorId = other.FloorId;
			}
			if (other.FloorType != RoleTowerFloorType.Normal)
			{
				FloorType = other.FloorType;
			}
			if (other.HasBranch)
			{
				HasBranch = other.HasBranch;
			}
			branchInfos_.Add((IEnumerable<RoleTowerFloorBranchInfo>)other.branchInfos_);
			if (other.PassRemainTimeMs != 0L)
			{
				PassRemainTimeMs = other.PassRemainTimeMs;
			}
			if (other.IsPassed)
			{
				IsPassed = other.IsPassed;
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
				FloorId = input.ReadInt32();
				break;
			case 16u:
				FloorType = (RoleTowerFloorType)input.ReadEnum();
				break;
			case 24u:
				HasBranch = input.ReadBool();
				break;
			case 34u:
				branchInfos_.AddEntriesFrom(ref input, _repeated_branchInfos_codec);
				break;
			case 48u:
				PassRemainTimeMs = input.ReadInt64();
				break;
			case 56u:
				IsPassed = input.ReadBool();
				break;
			}
		}
	}
}
