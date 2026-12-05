using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BuildingLevelUpResponse)]
public sealed class BuildingLevelUpResponse : IMessage<BuildingLevelUpResponse>, IMessage, IEquatable<BuildingLevelUpResponse>, IDeepCloneable<BuildingLevelUpResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 12;

	private ErrorCode errorCode_;

	public const int BuildingInfoFieldNumber = 4;

	private BuildingInfo buildingInfo_;

	public const int PeopleLikeFieldNumber = 15;

	private int peopleLike_;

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
	public BuildingInfo BuildingInfo
	{
		get
		{
			return buildingInfo_;
		}
		set
		{
			buildingInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PeopleLike
	{
		get
		{
			return peopleLike_;
		}
		set
		{
			peopleLike_ = value;
		}
	}

	public static BuildingLevelUpResponse Create()
	{
		return new BuildingLevelUpResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuildingLevelUpResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuildingLevelUpResponse(BuildingLevelUpResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		buildingInfo_ = ((other.buildingInfo_ != null) ? other.buildingInfo_.Clone() : null);
		peopleLike_ = other.peopleLike_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuildingLevelUpResponse Clone()
	{
		return new BuildingLevelUpResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BuildingLevelUpResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BuildingLevelUpResponse other)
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
		if (!object.Equals(BuildingInfo, other.BuildingInfo))
		{
			return false;
		}
		if (PeopleLike != other.PeopleLike)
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
		if (buildingInfo_ != null)
		{
			num ^= BuildingInfo.GetHashCode();
		}
		if (PeopleLike != 0)
		{
			num ^= PeopleLike.GetHashCode();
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
		if (buildingInfo_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)BuildingInfo);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)ErrorCode);
		}
		if (PeopleLike != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(PeopleLike);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (buildingInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuildingInfo);
		}
		if (PeopleLike != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PeopleLike);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BuildingLevelUpResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.buildingInfo_ != null)
		{
			if (buildingInfo_ == null)
			{
				BuildingInfo = new BuildingInfo();
			}
			BuildingInfo.MergeFrom(other.BuildingInfo);
		}
		if (other.PeopleLike != 0)
		{
			PeopleLike = other.PeopleLike;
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
			case 34u:
				if (buildingInfo_ == null)
				{
					BuildingInfo = new BuildingInfo();
				}
				input.ReadMessage((IMessage)(object)BuildingInfo);
				break;
			case 96u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 120u:
				PeopleLike = input.ReadInt32();
				break;
			}
		}
	}
}
