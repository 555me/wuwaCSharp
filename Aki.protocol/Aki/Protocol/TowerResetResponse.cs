using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TowerResetResponse)]
public sealed class TowerResetResponse : IMessage<TowerResetResponse>, IMessage, IEquatable<TowerResetResponse>, IDeepCloneable<TowerResetResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int TowerConfigIdFieldNumber = 12;

	private int towerConfigId_;

	public const int NeedUpdateSeasonFieldNumber = 2;

	private bool needUpdateSeason_;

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
	public int TowerConfigId
	{
		get
		{
			return towerConfigId_;
		}
		set
		{
			towerConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedUpdateSeason
	{
		get
		{
			return needUpdateSeason_;
		}
		set
		{
			needUpdateSeason_ = value;
		}
	}

	public static TowerResetResponse Create()
	{
		return new TowerResetResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerResetResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerResetResponse(TowerResetResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		towerConfigId_ = other.towerConfigId_;
		needUpdateSeason_ = other.needUpdateSeason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerResetResponse Clone()
	{
		return new TowerResetResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerResetResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerResetResponse other)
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
		if (TowerConfigId != other.TowerConfigId)
		{
			return false;
		}
		if (NeedUpdateSeason != other.NeedUpdateSeason)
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
		if (TowerConfigId != 0)
		{
			num ^= TowerConfigId.GetHashCode();
		}
		if (NeedUpdateSeason)
		{
			num ^= NeedUpdateSeason.GetHashCode();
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
		if (NeedUpdateSeason)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(NeedUpdateSeason);
		}
		if (TowerConfigId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(TowerConfigId);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ErrorCode);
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
		if (TowerConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerConfigId);
		}
		if (NeedUpdateSeason)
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
	public void MergeFrom(TowerResetResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.TowerConfigId != 0)
			{
				TowerConfigId = other.TowerConfigId;
			}
			if (other.NeedUpdateSeason)
			{
				NeedUpdateSeason = other.NeedUpdateSeason;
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
			case 16u:
				NeedUpdateSeason = input.ReadBool();
				break;
			case 96u:
				TowerConfigId = input.ReadInt32();
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
