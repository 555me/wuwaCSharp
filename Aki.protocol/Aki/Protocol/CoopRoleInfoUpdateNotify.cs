using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CoopRoleInfoUpdateNotify)]
public sealed class CoopRoleInfoUpdateNotify : IMessage<CoopRoleInfoUpdateNotify>, IMessage, IEquatable<CoopRoleInfoUpdateNotify>, IDeepCloneable<CoopRoleInfoUpdateNotify>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		CoopRoleInfo = 8,
		CoopTaskCompleteInfo = 3,
		PreCompleteId = 9
	}

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 15;

	private int activityId_;

	public const int CoopRoleInfoFieldNumber = 8;

	public const int CoopTaskCompleteInfoFieldNumber = 3;

	public const int PreCompleteIdFieldNumber = 9;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CoopRoleInfo CoopRoleInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.CoopRoleInfo)
			{
				return null;
			}
			return (CoopRoleInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.CoopRoleInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CoopTaskCompleteInfo CoopTaskCompleteInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.CoopTaskCompleteInfo)
			{
				return null;
			}
			return (CoopTaskCompleteInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.CoopTaskCompleteInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PreCompleteId
	{
		get
		{
			if (!HasPreCompleteId)
			{
				return 0;
			}
			return (int)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = DataOneofCase.PreCompleteId;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPreCompleteId => dataCase_ == DataOneofCase.PreCompleteId;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static CoopRoleInfoUpdateNotify Create()
	{
		return new CoopRoleInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CoopRoleInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CoopRoleInfoUpdateNotify(CoopRoleInfoUpdateNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		switch (other.DataCase)
		{
		case DataOneofCase.CoopRoleInfo:
			CoopRoleInfo = other.CoopRoleInfo.Clone();
			break;
		case DataOneofCase.CoopTaskCompleteInfo:
			CoopTaskCompleteInfo = other.CoopTaskCompleteInfo.Clone();
			break;
		case DataOneofCase.PreCompleteId:
			PreCompleteId = other.PreCompleteId;
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CoopRoleInfoUpdateNotify Clone()
	{
		return new CoopRoleInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPreCompleteId()
	{
		if (HasPreCompleteId)
		{
			ClearData();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CoopRoleInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CoopRoleInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!object.Equals(CoopRoleInfo, other.CoopRoleInfo))
		{
			return false;
		}
		if (!object.Equals(CoopTaskCompleteInfo, other.CoopTaskCompleteInfo))
		{
			return false;
		}
		if (PreCompleteId != other.PreCompleteId)
		{
			return false;
		}
		if (DataCase != other.DataCase)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.CoopRoleInfo)
		{
			num ^= CoopRoleInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.CoopTaskCompleteInfo)
		{
			num ^= CoopTaskCompleteInfo.GetHashCode();
		}
		if (HasPreCompleteId)
		{
			num ^= PreCompleteId.GetHashCode();
		}
		num ^= (int)dataCase_;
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
		if (dataCase_ == DataOneofCase.CoopTaskCompleteInfo)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)CoopTaskCompleteInfo);
		}
		if (dataCase_ == DataOneofCase.CoopRoleInfo)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)CoopRoleInfo);
		}
		if (HasPreCompleteId)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(PreCompleteId);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(ActivityId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (dataCase_ == DataOneofCase.CoopRoleInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CoopRoleInfo);
		}
		if (dataCase_ == DataOneofCase.CoopTaskCompleteInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CoopTaskCompleteInfo);
		}
		if (HasPreCompleteId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreCompleteId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CoopRoleInfoUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ActivityId != 0)
		{
			ActivityId = other.ActivityId;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.CoopRoleInfo:
			if (CoopRoleInfo == null)
			{
				CoopRoleInfo = new CoopRoleInfo();
			}
			CoopRoleInfo.MergeFrom(other.CoopRoleInfo);
			break;
		case DataOneofCase.CoopTaskCompleteInfo:
			if (CoopTaskCompleteInfo == null)
			{
				CoopTaskCompleteInfo = new CoopTaskCompleteInfo();
			}
			CoopTaskCompleteInfo.MergeFrom(other.CoopTaskCompleteInfo);
			break;
		case DataOneofCase.PreCompleteId:
			PreCompleteId = other.PreCompleteId;
			break;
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
			case 26u:
			{
				CoopTaskCompleteInfo coopTaskCompleteInfo = new CoopTaskCompleteInfo();
				if (dataCase_ == DataOneofCase.CoopTaskCompleteInfo)
				{
					coopTaskCompleteInfo.MergeFrom(CoopTaskCompleteInfo);
				}
				input.ReadMessage((IMessage)(object)coopTaskCompleteInfo);
				CoopTaskCompleteInfo = coopTaskCompleteInfo;
				break;
			}
			case 66u:
			{
				CoopRoleInfo coopRoleInfo = new CoopRoleInfo();
				if (dataCase_ == DataOneofCase.CoopRoleInfo)
				{
					coopRoleInfo.MergeFrom(CoopRoleInfo);
				}
				input.ReadMessage((IMessage)(object)coopRoleInfo);
				CoopRoleInfo = coopRoleInfo;
				break;
			}
			case 72u:
				PreCompleteId = input.ReadInt32();
				break;
			case 120u:
				ActivityId = input.ReadInt32();
				break;
			}
		}
	}
}
