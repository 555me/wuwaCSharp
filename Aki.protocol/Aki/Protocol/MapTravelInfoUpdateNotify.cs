using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MapTravelInfoUpdateNotify)]
public sealed class MapTravelInfoUpdateNotify : IMessage<MapTravelInfoUpdateNotify>, IMessage, IEquatable<MapTravelInfoUpdateNotify>, IDeepCloneable<MapTravelInfoUpdateNotify>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		ActivityTask = 12,
		UnLockMonsterId = 14,
		UnLockArea = 11,
		SoarLevel = 3
	}

	private UnknownFieldSet _unknownFields;

	public const int ActivityTaskFieldNumber = 12;

	public const int UnLockMonsterIdFieldNumber = 14;

	public const int UnLockAreaFieldNumber = 11;

	public const int SoarLevelFieldNumber = 3;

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
	public ActivityTask ActivityTask
	{
		get
		{
			if (dataCase_ != DataOneofCase.ActivityTask)
			{
				return null;
			}
			return (ActivityTask)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ActivityTask : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnLockMonsterId
	{
		get
		{
			if (!HasUnLockMonsterId)
			{
				return 0;
			}
			return (int)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = DataOneofCase.UnLockMonsterId;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUnLockMonsterId => dataCase_ == DataOneofCase.UnLockMonsterId;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnLockArea
	{
		get
		{
			if (!HasUnLockArea)
			{
				return 0;
			}
			return (int)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = DataOneofCase.UnLockArea;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUnLockArea => dataCase_ == DataOneofCase.UnLockArea;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SoarLevelPlayInfo SoarLevel
	{
		get
		{
			if (dataCase_ != DataOneofCase.SoarLevel)
			{
				return null;
			}
			return (SoarLevelPlayInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SoarLevel : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static MapTravelInfoUpdateNotify Create()
	{
		return new MapTravelInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapTravelInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapTravelInfoUpdateNotify(MapTravelInfoUpdateNotify other)
		: this()
	{
		switch (other.DataCase)
		{
		case DataOneofCase.ActivityTask:
			ActivityTask = other.ActivityTask.Clone();
			break;
		case DataOneofCase.UnLockMonsterId:
			UnLockMonsterId = other.UnLockMonsterId;
			break;
		case DataOneofCase.UnLockArea:
			UnLockArea = other.UnLockArea;
			break;
		case DataOneofCase.SoarLevel:
			SoarLevel = other.SoarLevel.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapTravelInfoUpdateNotify Clone()
	{
		return new MapTravelInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnLockMonsterId()
	{
		if (HasUnLockMonsterId)
		{
			ClearData();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnLockArea()
	{
		if (HasUnLockArea)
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
		return Equals(other as MapTravelInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MapTravelInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ActivityTask, other.ActivityTask))
		{
			return false;
		}
		if (UnLockMonsterId != other.UnLockMonsterId)
		{
			return false;
		}
		if (UnLockArea != other.UnLockArea)
		{
			return false;
		}
		if (!object.Equals(SoarLevel, other.SoarLevel))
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
		if (dataCase_ == DataOneofCase.ActivityTask)
		{
			num ^= ActivityTask.GetHashCode();
		}
		if (HasUnLockMonsterId)
		{
			num ^= UnLockMonsterId.GetHashCode();
		}
		if (HasUnLockArea)
		{
			num ^= UnLockArea.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SoarLevel)
		{
			num ^= SoarLevel.GetHashCode();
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
		if (dataCase_ == DataOneofCase.SoarLevel)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)SoarLevel);
		}
		if (HasUnLockArea)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(UnLockArea);
		}
		if (dataCase_ == DataOneofCase.ActivityTask)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)ActivityTask);
		}
		if (HasUnLockMonsterId)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(UnLockMonsterId);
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
		if (dataCase_ == DataOneofCase.ActivityTask)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivityTask);
		}
		if (HasUnLockMonsterId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnLockMonsterId);
		}
		if (HasUnLockArea)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnLockArea);
		}
		if (dataCase_ == DataOneofCase.SoarLevel)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SoarLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MapTravelInfoUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.ActivityTask:
			if (ActivityTask == null)
			{
				ActivityTask = new ActivityTask();
			}
			ActivityTask.MergeFrom(other.ActivityTask);
			break;
		case DataOneofCase.UnLockMonsterId:
			UnLockMonsterId = other.UnLockMonsterId;
			break;
		case DataOneofCase.UnLockArea:
			UnLockArea = other.UnLockArea;
			break;
		case DataOneofCase.SoarLevel:
			if (SoarLevel == null)
			{
				SoarLevel = new SoarLevelPlayInfo();
			}
			SoarLevel.MergeFrom(other.SoarLevel);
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
				SoarLevelPlayInfo soarLevelPlayInfo = new SoarLevelPlayInfo();
				if (dataCase_ == DataOneofCase.SoarLevel)
				{
					soarLevelPlayInfo.MergeFrom(SoarLevel);
				}
				input.ReadMessage((IMessage)(object)soarLevelPlayInfo);
				SoarLevel = soarLevelPlayInfo;
				break;
			}
			case 88u:
				UnLockArea = input.ReadInt32();
				break;
			case 98u:
			{
				ActivityTask activityTask = new ActivityTask();
				if (dataCase_ == DataOneofCase.ActivityTask)
				{
					activityTask.MergeFrom(ActivityTask);
				}
				input.ReadMessage((IMessage)(object)activityTask);
				ActivityTask = activityTask;
				break;
			}
			case 112u:
				UnLockMonsterId = input.ReadInt32();
				break;
			}
		}
	}
}
