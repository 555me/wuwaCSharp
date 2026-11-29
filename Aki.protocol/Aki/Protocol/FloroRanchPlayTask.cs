using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroRanchPlayTask : IMessage<FloroRanchPlayTask>, IMessage, IEquatable<FloroRanchPlayTask>, IDeepCloneable<FloroRanchPlayTask>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		DayStart = 2,
		Event = 3,
		Shop = 4,
		Gacha = 5,
		StageStart = 6,
		StageEnd = 7,
		UnitActions = 8,
		WageSettleTask = 9,
		FloroRanchPlayEvent = 10
	}

	private static readonly MessageParser<FloroRanchPlayTask> _parser = new MessageParser<FloroRanchPlayTask>((Func<FloroRanchPlayTask>)(() => new FloroRanchPlayTask()));

	private UnknownFieldSet _unknownFields;

	public const int TaskTypeFieldNumber = 1;

	private FloroRanchPlayTaskType taskType_;

	public const int DayStartFieldNumber = 2;

	public const int EventFieldNumber = 3;

	public const int ShopFieldNumber = 4;

	public const int GachaFieldNumber = 5;

	public const int StageStartFieldNumber = 6;

	public const int StageEndFieldNumber = 7;

	public const int UnitActionsFieldNumber = 8;

	public const int WageSettleTaskFieldNumber = 9;

	public const int FloroRanchPlayEventFieldNumber = 10;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FloroRanchPlayTask> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayTaskType TaskType
	{
		get
		{
			return taskType_;
		}
		set
		{
			taskType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchDayStart DayStart
	{
		get
		{
			if (dataCase_ != DataOneofCase.DayStart)
			{
				return null;
			}
			return (FloroRanchDayStart)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DayStart : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchEvent Event
	{
		get
		{
			if (dataCase_ != DataOneofCase.Event)
			{
				return null;
			}
			return (FloroRanchEvent)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Event : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchShop Shop
	{
		get
		{
			if (dataCase_ != DataOneofCase.Shop)
			{
				return null;
			}
			return (FloroRanchShop)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Shop : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchGacha Gacha
	{
		get
		{
			if (dataCase_ != DataOneofCase.Gacha)
			{
				return null;
			}
			return (FloroRanchGacha)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Gacha : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchStageStart StageStart
	{
		get
		{
			if (dataCase_ != DataOneofCase.StageStart)
			{
				return null;
			}
			return (FloroRanchStageStart)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.StageStart : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchStageEnd StageEnd
	{
		get
		{
			if (dataCase_ != DataOneofCase.StageEnd)
			{
				return null;
			}
			return (FloroRanchStageEnd)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.StageEnd : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitActions UnitActions
	{
		get
		{
			if (dataCase_ != DataOneofCase.UnitActions)
			{
				return null;
			}
			return (FRUnitActions)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.UnitActions : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchWageSettleTask WageSettleTask
	{
		get
		{
			if (dataCase_ != DataOneofCase.WageSettleTask)
			{
				return null;
			}
			return (FloroRanchWageSettleTask)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.WageSettleTask : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayEvent FloroRanchPlayEvent
	{
		get
		{
			if (dataCase_ != DataOneofCase.FloroRanchPlayEvent)
			{
				return null;
			}
			return (FloroRanchPlayEvent)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.FloroRanchPlayEvent : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static FloroRanchPlayTask Create()
	{
		return new FloroRanchPlayTask();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayTask()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayTask(FloroRanchPlayTask other)
		: this()
	{
		taskType_ = other.taskType_;
		switch (other.DataCase)
		{
		case DataOneofCase.DayStart:
			DayStart = other.DayStart.Clone();
			break;
		case DataOneofCase.Event:
			Event = other.Event.Clone();
			break;
		case DataOneofCase.Shop:
			Shop = other.Shop.Clone();
			break;
		case DataOneofCase.Gacha:
			Gacha = other.Gacha.Clone();
			break;
		case DataOneofCase.StageStart:
			StageStart = other.StageStart.Clone();
			break;
		case DataOneofCase.StageEnd:
			StageEnd = other.StageEnd.Clone();
			break;
		case DataOneofCase.UnitActions:
			UnitActions = other.UnitActions.Clone();
			break;
		case DataOneofCase.WageSettleTask:
			WageSettleTask = other.WageSettleTask.Clone();
			break;
		case DataOneofCase.FloroRanchPlayEvent:
			FloroRanchPlayEvent = other.FloroRanchPlayEvent.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayTask Clone()
	{
		return new FloroRanchPlayTask(this);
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
		return Equals(other as FloroRanchPlayTask);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlayTask other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TaskType != other.TaskType)
		{
			return false;
		}
		if (!object.Equals(DayStart, other.DayStart))
		{
			return false;
		}
		if (!object.Equals(Event, other.Event))
		{
			return false;
		}
		if (!object.Equals(Shop, other.Shop))
		{
			return false;
		}
		if (!object.Equals(Gacha, other.Gacha))
		{
			return false;
		}
		if (!object.Equals(StageStart, other.StageStart))
		{
			return false;
		}
		if (!object.Equals(StageEnd, other.StageEnd))
		{
			return false;
		}
		if (!object.Equals(UnitActions, other.UnitActions))
		{
			return false;
		}
		if (!object.Equals(WageSettleTask, other.WageSettleTask))
		{
			return false;
		}
		if (!object.Equals(FloroRanchPlayEvent, other.FloroRanchPlayEvent))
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
		if (TaskType != FloroRanchPlayTaskType.DayStart)
		{
			num ^= TaskType.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DayStart)
		{
			num ^= DayStart.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Event)
		{
			num ^= Event.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Shop)
		{
			num ^= Shop.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Gacha)
		{
			num ^= Gacha.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.StageStart)
		{
			num ^= StageStart.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.StageEnd)
		{
			num ^= StageEnd.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.UnitActions)
		{
			num ^= UnitActions.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.WageSettleTask)
		{
			num ^= WageSettleTask.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.FloroRanchPlayEvent)
		{
			num ^= FloroRanchPlayEvent.GetHashCode();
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
		if (TaskType != FloroRanchPlayTaskType.DayStart)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)TaskType);
		}
		if (dataCase_ == DataOneofCase.DayStart)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)DayStart);
		}
		if (dataCase_ == DataOneofCase.Event)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Event);
		}
		if (dataCase_ == DataOneofCase.Shop)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Shop);
		}
		if (dataCase_ == DataOneofCase.Gacha)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Gacha);
		}
		if (dataCase_ == DataOneofCase.StageStart)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)StageStart);
		}
		if (dataCase_ == DataOneofCase.StageEnd)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)StageEnd);
		}
		if (dataCase_ == DataOneofCase.UnitActions)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)UnitActions);
		}
		if (dataCase_ == DataOneofCase.WageSettleTask)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)WageSettleTask);
		}
		if (dataCase_ == DataOneofCase.FloroRanchPlayEvent)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)FloroRanchPlayEvent);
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
		if (TaskType != FloroRanchPlayTaskType.DayStart)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TaskType);
		}
		if (dataCase_ == DataOneofCase.DayStart)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DayStart);
		}
		if (dataCase_ == DataOneofCase.Event)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Event);
		}
		if (dataCase_ == DataOneofCase.Shop)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Shop);
		}
		if (dataCase_ == DataOneofCase.Gacha)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Gacha);
		}
		if (dataCase_ == DataOneofCase.StageStart)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StageStart);
		}
		if (dataCase_ == DataOneofCase.StageEnd)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StageEnd);
		}
		if (dataCase_ == DataOneofCase.UnitActions)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UnitActions);
		}
		if (dataCase_ == DataOneofCase.WageSettleTask)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)WageSettleTask);
		}
		if (dataCase_ == DataOneofCase.FloroRanchPlayEvent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FloroRanchPlayEvent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchPlayTask other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TaskType != FloroRanchPlayTaskType.DayStart)
		{
			TaskType = other.TaskType;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.DayStart:
			if (DayStart == null)
			{
				DayStart = new FloroRanchDayStart();
			}
			DayStart.MergeFrom(other.DayStart);
			break;
		case DataOneofCase.Event:
			if (Event == null)
			{
				Event = new FloroRanchEvent();
			}
			Event.MergeFrom(other.Event);
			break;
		case DataOneofCase.Shop:
			if (Shop == null)
			{
				Shop = new FloroRanchShop();
			}
			Shop.MergeFrom(other.Shop);
			break;
		case DataOneofCase.Gacha:
			if (Gacha == null)
			{
				Gacha = new FloroRanchGacha();
			}
			Gacha.MergeFrom(other.Gacha);
			break;
		case DataOneofCase.StageStart:
			if (StageStart == null)
			{
				StageStart = new FloroRanchStageStart();
			}
			StageStart.MergeFrom(other.StageStart);
			break;
		case DataOneofCase.StageEnd:
			if (StageEnd == null)
			{
				StageEnd = new FloroRanchStageEnd();
			}
			StageEnd.MergeFrom(other.StageEnd);
			break;
		case DataOneofCase.UnitActions:
			if (UnitActions == null)
			{
				UnitActions = new FRUnitActions();
			}
			UnitActions.MergeFrom(other.UnitActions);
			break;
		case DataOneofCase.WageSettleTask:
			if (WageSettleTask == null)
			{
				WageSettleTask = new FloroRanchWageSettleTask();
			}
			WageSettleTask.MergeFrom(other.WageSettleTask);
			break;
		case DataOneofCase.FloroRanchPlayEvent:
			if (FloroRanchPlayEvent == null)
			{
				FloroRanchPlayEvent = new FloroRanchPlayEvent();
			}
			FloroRanchPlayEvent.MergeFrom(other.FloroRanchPlayEvent);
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
			case 8u:
				TaskType = (FloroRanchPlayTaskType)input.ReadEnum();
				break;
			case 18u:
			{
				FloroRanchDayStart floroRanchDayStart = new FloroRanchDayStart();
				if (dataCase_ == DataOneofCase.DayStart)
				{
					floroRanchDayStart.MergeFrom(DayStart);
				}
				input.ReadMessage((IMessage)(object)floroRanchDayStart);
				DayStart = floroRanchDayStart;
				break;
			}
			case 26u:
			{
				FloroRanchEvent floroRanchEvent = new FloroRanchEvent();
				if (dataCase_ == DataOneofCase.Event)
				{
					floroRanchEvent.MergeFrom(Event);
				}
				input.ReadMessage((IMessage)(object)floroRanchEvent);
				Event = floroRanchEvent;
				break;
			}
			case 34u:
			{
				FloroRanchShop floroRanchShop = new FloroRanchShop();
				if (dataCase_ == DataOneofCase.Shop)
				{
					floroRanchShop.MergeFrom(Shop);
				}
				input.ReadMessage((IMessage)(object)floroRanchShop);
				Shop = floroRanchShop;
				break;
			}
			case 42u:
			{
				FloroRanchGacha floroRanchGacha = new FloroRanchGacha();
				if (dataCase_ == DataOneofCase.Gacha)
				{
					floroRanchGacha.MergeFrom(Gacha);
				}
				input.ReadMessage((IMessage)(object)floroRanchGacha);
				Gacha = floroRanchGacha;
				break;
			}
			case 50u:
			{
				FloroRanchStageStart floroRanchStageStart = new FloroRanchStageStart();
				if (dataCase_ == DataOneofCase.StageStart)
				{
					floroRanchStageStart.MergeFrom(StageStart);
				}
				input.ReadMessage((IMessage)(object)floroRanchStageStart);
				StageStart = floroRanchStageStart;
				break;
			}
			case 58u:
			{
				FloroRanchStageEnd floroRanchStageEnd = new FloroRanchStageEnd();
				if (dataCase_ == DataOneofCase.StageEnd)
				{
					floroRanchStageEnd.MergeFrom(StageEnd);
				}
				input.ReadMessage((IMessage)(object)floroRanchStageEnd);
				StageEnd = floroRanchStageEnd;
				break;
			}
			case 66u:
			{
				FRUnitActions fRUnitActions = new FRUnitActions();
				if (dataCase_ == DataOneofCase.UnitActions)
				{
					fRUnitActions.MergeFrom(UnitActions);
				}
				input.ReadMessage((IMessage)(object)fRUnitActions);
				UnitActions = fRUnitActions;
				break;
			}
			case 74u:
			{
				FloroRanchWageSettleTask floroRanchWageSettleTask = new FloroRanchWageSettleTask();
				if (dataCase_ == DataOneofCase.WageSettleTask)
				{
					floroRanchWageSettleTask.MergeFrom(WageSettleTask);
				}
				input.ReadMessage((IMessage)(object)floroRanchWageSettleTask);
				WageSettleTask = floroRanchWageSettleTask;
				break;
			}
			case 82u:
			{
				FloroRanchPlayEvent floroRanchPlayEvent = new FloroRanchPlayEvent();
				if (dataCase_ == DataOneofCase.FloroRanchPlayEvent)
				{
					floroRanchPlayEvent.MergeFrom(FloroRanchPlayEvent);
				}
				input.ReadMessage((IMessage)(object)floroRanchPlayEvent);
				FloroRanchPlayEvent = floroRanchPlayEvent;
				break;
			}
			}
		}
	}
}
