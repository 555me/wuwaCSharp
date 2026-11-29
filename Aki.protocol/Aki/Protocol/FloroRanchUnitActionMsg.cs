using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroRanchUnitActionMsg : IMessage<FloroRanchUnitActionMsg>, IMessage, IEquatable<FloroRanchUnitActionMsg>, IDeepCloneable<FloroRanchUnitActionMsg>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		BuffOpGroup = 3,
		UnitOpGroup = 4,
		ResourcesChange = 5,
		EatingGroup = 6,
		EvolveUpdate = 7,
		MixAction = 8,
		SacrificeAction = 9,
		ActionInfo = 10,
		ChangePointAction = 11,
		ActionStop = 12,
		ToyLvUp = 13,
		ChangeTag = 14,
		TributeChange = 15,
		SelfDefineValue = 16
	}

	private static readonly MessageParser<FloroRanchUnitActionMsg> _parser = new MessageParser<FloroRanchUnitActionMsg>((Func<FloroRanchUnitActionMsg>)(() => new FloroRanchUnitActionMsg()));

	private UnknownFieldSet _unknownFields;

	public const int UnitActionTypeFieldNumber = 1;

	private FloroRanchUnitActionType unitActionType_;

	public const int CasterFieldNumber = 2;

	private int caster_;

	public const int BuffOpGroupFieldNumber = 3;

	public const int UnitOpGroupFieldNumber = 4;

	public const int ResourcesChangeFieldNumber = 5;

	public const int EatingGroupFieldNumber = 6;

	public const int EvolveUpdateFieldNumber = 7;

	public const int MixActionFieldNumber = 8;

	public const int SacrificeActionFieldNumber = 9;

	public const int ActionInfoFieldNumber = 10;

	public const int ChangePointActionFieldNumber = 11;

	public const int ActionStopFieldNumber = 12;

	public const int ToyLvUpFieldNumber = 13;

	public const int ChangeTagFieldNumber = 14;

	public const int TributeChangeFieldNumber = 15;

	public const int SelfDefineValueFieldNumber = 16;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FloroRanchUnitActionMsg> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchUnitActionType UnitActionType
	{
		get
		{
			return unitActionType_;
		}
		set
		{
			unitActionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Caster
	{
		get
		{
			return caster_;
		}
		set
		{
			caster_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitBuffOperateActionGroup BuffOpGroup
	{
		get
		{
			if (dataCase_ != DataOneofCase.BuffOpGroup)
			{
				return null;
			}
			return (FRUnitBuffOperateActionGroup)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.BuffOpGroup : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitOperateActionGroup UnitOpGroup
	{
		get
		{
			if (dataCase_ != DataOneofCase.UnitOpGroup)
			{
				return null;
			}
			return (FRUnitOperateActionGroup)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.UnitOpGroup : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitResourcesChangeAction ResourcesChange
	{
		get
		{
			if (dataCase_ != DataOneofCase.ResourcesChange)
			{
				return null;
			}
			return (FRUnitResourcesChangeAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ResourcesChange : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitEatingActionGroup EatingGroup
	{
		get
		{
			if (dataCase_ != DataOneofCase.EatingGroup)
			{
				return null;
			}
			return (FRUnitEatingActionGroup)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.EatingGroup : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FREvolveUpdateAction EvolveUpdate
	{
		get
		{
			if (dataCase_ != DataOneofCase.EvolveUpdate)
			{
				return null;
			}
			return (FREvolveUpdateAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.EvolveUpdate : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRMixAction MixAction
	{
		get
		{
			if (dataCase_ != DataOneofCase.MixAction)
			{
				return null;
			}
			return (FRMixAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MixAction : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRSacrifice SacrificeAction
	{
		get
		{
			if (dataCase_ != DataOneofCase.SacrificeAction)
			{
				return null;
			}
			return (FRSacrifice)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SacrificeAction : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRDebugActionInfo ActionInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.ActionInfo)
			{
				return null;
			}
			return (FRDebugActionInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ActionInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRChangePointAction ChangePointAction
	{
		get
		{
			if (dataCase_ != DataOneofCase.ChangePointAction)
			{
				return null;
			}
			return (FRChangePointAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ChangePointAction : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRActionStop ActionStop
	{
		get
		{
			if (dataCase_ != DataOneofCase.ActionStop)
			{
				return null;
			}
			return (FRActionStop)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ActionStop : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRActionToyLvUp ToyLvUp
	{
		get
		{
			if (dataCase_ != DataOneofCase.ToyLvUp)
			{
				return null;
			}
			return (FRActionToyLvUp)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ToyLvUp : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRActionChangeTag ChangeTag
	{
		get
		{
			if (dataCase_ != DataOneofCase.ChangeTag)
			{
				return null;
			}
			return (FRActionChangeTag)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ChangeTag : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRActionStageTributeChange TributeChange
	{
		get
		{
			if (dataCase_ != DataOneofCase.TributeChange)
			{
				return null;
			}
			return (FRActionStageTributeChange)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TributeChange : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRActionSelfDefineValue SelfDefineValue
	{
		get
		{
			if (dataCase_ != DataOneofCase.SelfDefineValue)
			{
				return null;
			}
			return (FRActionSelfDefineValue)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SelfDefineValue : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static FloroRanchUnitActionMsg Create()
	{
		return new FloroRanchUnitActionMsg();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchUnitActionMsg()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchUnitActionMsg(FloroRanchUnitActionMsg other)
		: this()
	{
		unitActionType_ = other.unitActionType_;
		caster_ = other.caster_;
		switch (other.DataCase)
		{
		case DataOneofCase.BuffOpGroup:
			BuffOpGroup = other.BuffOpGroup.Clone();
			break;
		case DataOneofCase.UnitOpGroup:
			UnitOpGroup = other.UnitOpGroup.Clone();
			break;
		case DataOneofCase.ResourcesChange:
			ResourcesChange = other.ResourcesChange.Clone();
			break;
		case DataOneofCase.EatingGroup:
			EatingGroup = other.EatingGroup.Clone();
			break;
		case DataOneofCase.EvolveUpdate:
			EvolveUpdate = other.EvolveUpdate.Clone();
			break;
		case DataOneofCase.MixAction:
			MixAction = other.MixAction.Clone();
			break;
		case DataOneofCase.SacrificeAction:
			SacrificeAction = other.SacrificeAction.Clone();
			break;
		case DataOneofCase.ActionInfo:
			ActionInfo = other.ActionInfo.Clone();
			break;
		case DataOneofCase.ChangePointAction:
			ChangePointAction = other.ChangePointAction.Clone();
			break;
		case DataOneofCase.ActionStop:
			ActionStop = other.ActionStop.Clone();
			break;
		case DataOneofCase.ToyLvUp:
			ToyLvUp = other.ToyLvUp.Clone();
			break;
		case DataOneofCase.ChangeTag:
			ChangeTag = other.ChangeTag.Clone();
			break;
		case DataOneofCase.TributeChange:
			TributeChange = other.TributeChange.Clone();
			break;
		case DataOneofCase.SelfDefineValue:
			SelfDefineValue = other.SelfDefineValue.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchUnitActionMsg Clone()
	{
		return new FloroRanchUnitActionMsg(this);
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
		return Equals(other as FloroRanchUnitActionMsg);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchUnitActionMsg other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UnitActionType != other.UnitActionType)
		{
			return false;
		}
		if (Caster != other.Caster)
		{
			return false;
		}
		if (!object.Equals(BuffOpGroup, other.BuffOpGroup))
		{
			return false;
		}
		if (!object.Equals(UnitOpGroup, other.UnitOpGroup))
		{
			return false;
		}
		if (!object.Equals(ResourcesChange, other.ResourcesChange))
		{
			return false;
		}
		if (!object.Equals(EatingGroup, other.EatingGroup))
		{
			return false;
		}
		if (!object.Equals(EvolveUpdate, other.EvolveUpdate))
		{
			return false;
		}
		if (!object.Equals(MixAction, other.MixAction))
		{
			return false;
		}
		if (!object.Equals(SacrificeAction, other.SacrificeAction))
		{
			return false;
		}
		if (!object.Equals(ActionInfo, other.ActionInfo))
		{
			return false;
		}
		if (!object.Equals(ChangePointAction, other.ChangePointAction))
		{
			return false;
		}
		if (!object.Equals(ActionStop, other.ActionStop))
		{
			return false;
		}
		if (!object.Equals(ToyLvUp, other.ToyLvUp))
		{
			return false;
		}
		if (!object.Equals(ChangeTag, other.ChangeTag))
		{
			return false;
		}
		if (!object.Equals(TributeChange, other.TributeChange))
		{
			return false;
		}
		if (!object.Equals(SelfDefineValue, other.SelfDefineValue))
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
		if (UnitActionType != FloroRanchUnitActionType.OpBuff)
		{
			num ^= UnitActionType.GetHashCode();
		}
		if (Caster != 0)
		{
			num ^= Caster.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.BuffOpGroup)
		{
			num ^= BuffOpGroup.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.UnitOpGroup)
		{
			num ^= UnitOpGroup.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ResourcesChange)
		{
			num ^= ResourcesChange.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.EatingGroup)
		{
			num ^= EatingGroup.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.EvolveUpdate)
		{
			num ^= EvolveUpdate.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MixAction)
		{
			num ^= MixAction.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SacrificeAction)
		{
			num ^= SacrificeAction.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ActionInfo)
		{
			num ^= ActionInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ChangePointAction)
		{
			num ^= ChangePointAction.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ActionStop)
		{
			num ^= ActionStop.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ToyLvUp)
		{
			num ^= ToyLvUp.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ChangeTag)
		{
			num ^= ChangeTag.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.TributeChange)
		{
			num ^= TributeChange.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SelfDefineValue)
		{
			num ^= SelfDefineValue.GetHashCode();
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
		if (UnitActionType != FloroRanchUnitActionType.OpBuff)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)UnitActionType);
		}
		if (Caster != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Caster);
		}
		if (dataCase_ == DataOneofCase.BuffOpGroup)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)BuffOpGroup);
		}
		if (dataCase_ == DataOneofCase.UnitOpGroup)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)UnitOpGroup);
		}
		if (dataCase_ == DataOneofCase.ResourcesChange)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)ResourcesChange);
		}
		if (dataCase_ == DataOneofCase.EatingGroup)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)EatingGroup);
		}
		if (dataCase_ == DataOneofCase.EvolveUpdate)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)EvolveUpdate);
		}
		if (dataCase_ == DataOneofCase.MixAction)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)MixAction);
		}
		if (dataCase_ == DataOneofCase.SacrificeAction)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)SacrificeAction);
		}
		if (dataCase_ == DataOneofCase.ActionInfo)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)ActionInfo);
		}
		if (dataCase_ == DataOneofCase.ChangePointAction)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)ChangePointAction);
		}
		if (dataCase_ == DataOneofCase.ActionStop)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)ActionStop);
		}
		if (dataCase_ == DataOneofCase.ToyLvUp)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)ToyLvUp);
		}
		if (dataCase_ == DataOneofCase.ChangeTag)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)ChangeTag);
		}
		if (dataCase_ == DataOneofCase.TributeChange)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)TributeChange);
		}
		if (dataCase_ == DataOneofCase.SelfDefineValue)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)SelfDefineValue);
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
		if (UnitActionType != FloroRanchUnitActionType.OpBuff)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UnitActionType);
		}
		if (Caster != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Caster);
		}
		if (dataCase_ == DataOneofCase.BuffOpGroup)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffOpGroup);
		}
		if (dataCase_ == DataOneofCase.UnitOpGroup)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UnitOpGroup);
		}
		if (dataCase_ == DataOneofCase.ResourcesChange)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ResourcesChange);
		}
		if (dataCase_ == DataOneofCase.EatingGroup)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EatingGroup);
		}
		if (dataCase_ == DataOneofCase.EvolveUpdate)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EvolveUpdate);
		}
		if (dataCase_ == DataOneofCase.MixAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MixAction);
		}
		if (dataCase_ == DataOneofCase.SacrificeAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SacrificeAction);
		}
		if (dataCase_ == DataOneofCase.ActionInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActionInfo);
		}
		if (dataCase_ == DataOneofCase.ChangePointAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangePointAction);
		}
		if (dataCase_ == DataOneofCase.ActionStop)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActionStop);
		}
		if (dataCase_ == DataOneofCase.ToyLvUp)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ToyLvUp);
		}
		if (dataCase_ == DataOneofCase.ChangeTag)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangeTag);
		}
		if (dataCase_ == DataOneofCase.TributeChange)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TributeChange);
		}
		if (dataCase_ == DataOneofCase.SelfDefineValue)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SelfDefineValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchUnitActionMsg other)
	{
		if (other == null)
		{
			return;
		}
		if (other.UnitActionType != FloroRanchUnitActionType.OpBuff)
		{
			UnitActionType = other.UnitActionType;
		}
		if (other.Caster != 0)
		{
			Caster = other.Caster;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.BuffOpGroup:
			if (BuffOpGroup == null)
			{
				BuffOpGroup = new FRUnitBuffOperateActionGroup();
			}
			BuffOpGroup.MergeFrom(other.BuffOpGroup);
			break;
		case DataOneofCase.UnitOpGroup:
			if (UnitOpGroup == null)
			{
				UnitOpGroup = new FRUnitOperateActionGroup();
			}
			UnitOpGroup.MergeFrom(other.UnitOpGroup);
			break;
		case DataOneofCase.ResourcesChange:
			if (ResourcesChange == null)
			{
				ResourcesChange = new FRUnitResourcesChangeAction();
			}
			ResourcesChange.MergeFrom(other.ResourcesChange);
			break;
		case DataOneofCase.EatingGroup:
			if (EatingGroup == null)
			{
				EatingGroup = new FRUnitEatingActionGroup();
			}
			EatingGroup.MergeFrom(other.EatingGroup);
			break;
		case DataOneofCase.EvolveUpdate:
			if (EvolveUpdate == null)
			{
				EvolveUpdate = new FREvolveUpdateAction();
			}
			EvolveUpdate.MergeFrom(other.EvolveUpdate);
			break;
		case DataOneofCase.MixAction:
			if (MixAction == null)
			{
				MixAction = new FRMixAction();
			}
			MixAction.MergeFrom(other.MixAction);
			break;
		case DataOneofCase.SacrificeAction:
			if (SacrificeAction == null)
			{
				SacrificeAction = new FRSacrifice();
			}
			SacrificeAction.MergeFrom(other.SacrificeAction);
			break;
		case DataOneofCase.ActionInfo:
			if (ActionInfo == null)
			{
				ActionInfo = new FRDebugActionInfo();
			}
			ActionInfo.MergeFrom(other.ActionInfo);
			break;
		case DataOneofCase.ChangePointAction:
			if (ChangePointAction == null)
			{
				ChangePointAction = new FRChangePointAction();
			}
			ChangePointAction.MergeFrom(other.ChangePointAction);
			break;
		case DataOneofCase.ActionStop:
			if (ActionStop == null)
			{
				ActionStop = new FRActionStop();
			}
			ActionStop.MergeFrom(other.ActionStop);
			break;
		case DataOneofCase.ToyLvUp:
			if (ToyLvUp == null)
			{
				ToyLvUp = new FRActionToyLvUp();
			}
			ToyLvUp.MergeFrom(other.ToyLvUp);
			break;
		case DataOneofCase.ChangeTag:
			if (ChangeTag == null)
			{
				ChangeTag = new FRActionChangeTag();
			}
			ChangeTag.MergeFrom(other.ChangeTag);
			break;
		case DataOneofCase.TributeChange:
			if (TributeChange == null)
			{
				TributeChange = new FRActionStageTributeChange();
			}
			TributeChange.MergeFrom(other.TributeChange);
			break;
		case DataOneofCase.SelfDefineValue:
			if (SelfDefineValue == null)
			{
				SelfDefineValue = new FRActionSelfDefineValue();
			}
			SelfDefineValue.MergeFrom(other.SelfDefineValue);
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
				UnitActionType = (FloroRanchUnitActionType)input.ReadEnum();
				break;
			case 16u:
				Caster = input.ReadInt32();
				break;
			case 26u:
			{
				FRUnitBuffOperateActionGroup fRUnitBuffOperateActionGroup = new FRUnitBuffOperateActionGroup();
				if (dataCase_ == DataOneofCase.BuffOpGroup)
				{
					fRUnitBuffOperateActionGroup.MergeFrom(BuffOpGroup);
				}
				input.ReadMessage((IMessage)(object)fRUnitBuffOperateActionGroup);
				BuffOpGroup = fRUnitBuffOperateActionGroup;
				break;
			}
			case 34u:
			{
				FRUnitOperateActionGroup fRUnitOperateActionGroup = new FRUnitOperateActionGroup();
				if (dataCase_ == DataOneofCase.UnitOpGroup)
				{
					fRUnitOperateActionGroup.MergeFrom(UnitOpGroup);
				}
				input.ReadMessage((IMessage)(object)fRUnitOperateActionGroup);
				UnitOpGroup = fRUnitOperateActionGroup;
				break;
			}
			case 42u:
			{
				FRUnitResourcesChangeAction fRUnitResourcesChangeAction = new FRUnitResourcesChangeAction();
				if (dataCase_ == DataOneofCase.ResourcesChange)
				{
					fRUnitResourcesChangeAction.MergeFrom(ResourcesChange);
				}
				input.ReadMessage((IMessage)(object)fRUnitResourcesChangeAction);
				ResourcesChange = fRUnitResourcesChangeAction;
				break;
			}
			case 50u:
			{
				FRUnitEatingActionGroup fRUnitEatingActionGroup = new FRUnitEatingActionGroup();
				if (dataCase_ == DataOneofCase.EatingGroup)
				{
					fRUnitEatingActionGroup.MergeFrom(EatingGroup);
				}
				input.ReadMessage((IMessage)(object)fRUnitEatingActionGroup);
				EatingGroup = fRUnitEatingActionGroup;
				break;
			}
			case 58u:
			{
				FREvolveUpdateAction fREvolveUpdateAction = new FREvolveUpdateAction();
				if (dataCase_ == DataOneofCase.EvolveUpdate)
				{
					fREvolveUpdateAction.MergeFrom(EvolveUpdate);
				}
				input.ReadMessage((IMessage)(object)fREvolveUpdateAction);
				EvolveUpdate = fREvolveUpdateAction;
				break;
			}
			case 66u:
			{
				FRMixAction fRMixAction = new FRMixAction();
				if (dataCase_ == DataOneofCase.MixAction)
				{
					fRMixAction.MergeFrom(MixAction);
				}
				input.ReadMessage((IMessage)(object)fRMixAction);
				MixAction = fRMixAction;
				break;
			}
			case 74u:
			{
				FRSacrifice fRSacrifice = new FRSacrifice();
				if (dataCase_ == DataOneofCase.SacrificeAction)
				{
					fRSacrifice.MergeFrom(SacrificeAction);
				}
				input.ReadMessage((IMessage)(object)fRSacrifice);
				SacrificeAction = fRSacrifice;
				break;
			}
			case 82u:
			{
				FRDebugActionInfo fRDebugActionInfo = new FRDebugActionInfo();
				if (dataCase_ == DataOneofCase.ActionInfo)
				{
					fRDebugActionInfo.MergeFrom(ActionInfo);
				}
				input.ReadMessage((IMessage)(object)fRDebugActionInfo);
				ActionInfo = fRDebugActionInfo;
				break;
			}
			case 90u:
			{
				FRChangePointAction fRChangePointAction = new FRChangePointAction();
				if (dataCase_ == DataOneofCase.ChangePointAction)
				{
					fRChangePointAction.MergeFrom(ChangePointAction);
				}
				input.ReadMessage((IMessage)(object)fRChangePointAction);
				ChangePointAction = fRChangePointAction;
				break;
			}
			case 98u:
			{
				FRActionStop fRActionStop = new FRActionStop();
				if (dataCase_ == DataOneofCase.ActionStop)
				{
					fRActionStop.MergeFrom(ActionStop);
				}
				input.ReadMessage((IMessage)(object)fRActionStop);
				ActionStop = fRActionStop;
				break;
			}
			case 106u:
			{
				FRActionToyLvUp fRActionToyLvUp = new FRActionToyLvUp();
				if (dataCase_ == DataOneofCase.ToyLvUp)
				{
					fRActionToyLvUp.MergeFrom(ToyLvUp);
				}
				input.ReadMessage((IMessage)(object)fRActionToyLvUp);
				ToyLvUp = fRActionToyLvUp;
				break;
			}
			case 114u:
			{
				FRActionChangeTag fRActionChangeTag = new FRActionChangeTag();
				if (dataCase_ == DataOneofCase.ChangeTag)
				{
					fRActionChangeTag.MergeFrom(ChangeTag);
				}
				input.ReadMessage((IMessage)(object)fRActionChangeTag);
				ChangeTag = fRActionChangeTag;
				break;
			}
			case 122u:
			{
				FRActionStageTributeChange fRActionStageTributeChange = new FRActionStageTributeChange();
				if (dataCase_ == DataOneofCase.TributeChange)
				{
					fRActionStageTributeChange.MergeFrom(TributeChange);
				}
				input.ReadMessage((IMessage)(object)fRActionStageTributeChange);
				TributeChange = fRActionStageTributeChange;
				break;
			}
			case 130u:
			{
				FRActionSelfDefineValue fRActionSelfDefineValue = new FRActionSelfDefineValue();
				if (dataCase_ == DataOneofCase.SelfDefineValue)
				{
					fRActionSelfDefineValue.MergeFrom(SelfDefineValue);
				}
				input.ReadMessage((IMessage)(object)fRActionSelfDefineValue);
				SelfDefineValue = fRActionSelfDefineValue;
				break;
			}
			}
		}
	}
}
